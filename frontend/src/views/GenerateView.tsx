import { useRef, useState, type SyntheticEvent } from 'react';

const questionTypes = {
  MultipleChoice: 'Výběr z možností',
  TrueFalse: 'Pravda / nepravda',
  ShortAnswer: 'Krátká odpověď',
  FillInTheBlank: 'Doplňování',
  Matching: 'Přiřazování',
  Open: 'Otevřená otázka',
};

type Worksheet = {
  title: string;
  questions: {
    order: number;
    prompt: string;
    options: string[];
    correctAnswer: string | null;
    points: number;
  }[];
};

async function post<T>(path: string, init: RequestInit): Promise<T> {
  const response = await fetch(path, { ...init, method: 'POST' });
  if (!response.ok) {
    const message = response.headers.get('content-type')?.includes('text/plain')
      ? await response.text()
      : '';
    throw new Error(
      message || `Požadavek se nezdařil (HTTP ${response.status}).`,
    );
  }
  return response.json();
}

const inputClass =
  'mt-1 w-full rounded-md border border-stone-300 bg-white px-3 py-2';

export default function GenerateView() {
  const [result, setResult] = useState<{
    worksheet: Worksheet;
    showPoints: boolean;
  } | null>(null);
  const [pending, setPending] = useState(false);
  const [error, setError] = useState('');
  const [files, setFiles] = useState<File[]>([]);
  const uploaded = useRef(new Map<File, string>());
  const submitting = useRef(false);

  async function handleGenerate(
    event: SyntheticEvent<HTMLFormElement, SubmitEvent>,
  ) {
    event.preventDefault();
    if (submitting.current) return;

    const form = new FormData(event.currentTarget);
    const subject = String(form.get('subject')).trim();
    const topic = String(form.get('topic')).trim();
    const gradeLevel = String(form.get('gradeLevel')).trim();
    const selectedTypes = form.getAll('questionTypes');

    if (!subject || !topic || !gradeLevel || selectedTypes.length === 0) {
      setError(
        'Vyplňte předmět, téma a ročník a vyberte alespoň jeden typ otázky.',
      );
      return;
    }

    submitting.current = true;
    setPending(true);
    setError('');

    try {
      const sourceDocumentIds: string[] = [];
      for (const file of files) {
        let id = uploaded.current.get(file);
        if (!id) {
          const body = new FormData();
          body.append('file', file);
          try {
            const source = await post<{ id: string }>('/api/sources', { body });
            id = source.id;
            uploaded.current.set(file, id);
          } catch (err) {
            const reason = err instanceof Error ? err.message : '';
            throw new Error(
              `Soubor „${file.name}“ se nepodařilo nahrát. ${reason}`,
              {
                cause: err,
              },
            );
          }
        }
        sourceDocumentIds.push(id);
      }

      const worksheet = await post<Worksheet>('/api/worksheets/generate', {
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          subject,
          topic,
          gradeLevel,
          sourceDocumentIds,
          questionCount: Number(form.get('questionCount')),
          questionTypes: selectedTypes,
          includeAnswers: form.has('includeAnswers'),
          includePoints: form.has('includePoints'),
          additionalNotes: String(form.get('additionalNotes')).trim() || null,
        }),
      });

      setResult({ worksheet, showPoints: form.has('includePoints') });
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Generování se nezdařilo.');
    } finally {
      submitting.current = false;
      setPending(false);
    }
  }

  return (
    <section className="mx-auto max-w-2xl">
      <h1 className="mb-6 text-2xl font-semibold">Generovat pracovní list</h1>
      <form onSubmit={handleGenerate} aria-busy={pending}>
        <fieldset disabled={pending} className="grid gap-4">
          <div className="grid gap-4 sm:grid-cols-2">
            <label>
              Předmět
              <input name="subject" required className={inputClass} />
            </label>
            <label>
              Ročník
              <input name="gradeLevel" required className={inputClass} />
            </label>
          </div>
          <label>
            Téma
            <input name="topic" required className={inputClass} />
          </label>
          <label>
            Počet otázek
            <input
              type="number"
              name="questionCount"
              min={1}
              max={100}
              defaultValue={10}
              required
              className={inputClass}
            />
          </label>
          <fieldset className="grid gap-2 sm:grid-cols-2">
            <legend className="mb-2">Typy otázek</legend>
            {Object.entries(questionTypes).map(([type, label]) => (
              <label key={type} className="flex items-center gap-2">
                <input
                  type="checkbox"
                  name="questionTypes"
                  value={type}
                  defaultChecked={
                    type === 'MultipleChoice' || type === 'ShortAnswer'
                  }
                />
                {label}
              </label>
            ))}
          </fieldset>
          <label>
            Zdrojové materiály (volitelné)
            <input
              type="file"
              multiple
              accept=".pdf,.txt,.md,.png,.jpg,.jpeg,.webp,.docx,.pptx,.odt,.odp"
              onChange={(event) => {
                uploaded.current.clear();
                setFiles(Array.from(event.currentTarget.files ?? []));
              }}
              className={inputClass}
            />
          </label>
          <label>
            Poznámky pro generování (volitelné)
            <textarea name="additionalNotes" rows={3} className={inputClass} />
          </label>
          <label className="flex items-center gap-2">
            <input type="checkbox" name="includeAnswers" />
            Přidat správné odpovědi
          </label>
          <label className="flex items-center gap-2">
            <input type="checkbox" name="includePoints" />
            Přidat bodové hodnocení
          </label>
          <button
            type="submit"
            className="justify-self-start rounded-md bg-teal-700 px-4 py-2 font-medium text-white hover:bg-teal-800 disabled:opacity-60">
            {pending
              ? 'Zpracovávám pracovní list…'
              : 'Vygenerovat pracovní list'}
          </button>
        </fieldset>
      </form>

      {error && (
        <p role="alert" className="mt-4 rounded-md bg-red-50 p-3 text-red-800">
          {error}
        </p>
      )}

      {result && (
        <article className="mt-8 rounded-lg border border-stone-200 bg-white p-6">
          <h2 className="mb-4 text-xl font-semibold">
            {result.worksheet.title}
          </h2>
          <ol className="list-decimal space-y-4 pl-5">
            {result.worksheet.questions.map((question) => (
              <li key={question.order}>
                <p className="whitespace-pre-wrap">
                  {question.prompt}
                  {result.showPoints && (
                    <span className="ml-2 text-sm text-stone-600">
                      ({question.points} b.)
                    </span>
                  )}
                </p>
                {question.options.length > 0 && (
                  <ul className="list-disc pl-5">
                    {question.options.map((option, index) => (
                      <li key={index}>{option}</li>
                    ))}
                  </ul>
                )}
              </li>
            ))}
          </ol>
          {result.worksheet.questions.some(
            (question) => question.correctAnswer,
          ) && (
            <details className="mt-6 border-t border-stone-200 pt-4">
              <summary className="cursor-pointer font-medium">
                Správné odpovědi
              </summary>
              <ol className="mt-2 list-decimal space-y-2 pl-5">
                {result.worksheet.questions
                  .filter((question) => question.correctAnswer)
                  .map((question) => (
                    <li key={question.order} value={question.order}>
                      {question.correctAnswer}
                    </li>
                  ))}
              </ol>
            </details>
          )}
        </article>
      )}
    </section>
  );
}
