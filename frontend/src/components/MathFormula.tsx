import { useMemo } from 'react';
import katex from 'katex';
import 'katex/dist/katex.min.css';

export function MathFormula({ latex }: { latex: string }) {
  const html = useMemo(() => {
    try {
      return katex.renderToString(latex, {
        displayMode: true,
        output: 'html',
        throwOnError: false,
        strict: false,
        trust: false,
        maxSize: 10,
        maxExpand: 200,
      });
    } catch {
      return '';
    }
  }, [latex]);

  if (!html) {
    return (
      <div className="bg-subtle rounded-[10px] px-4 py-3 font-mono text-xs overflow-x-auto">
        {latex}
      </div>
    );
  }

  return (
    <div
      className="bg-subtle rounded-[12px] px-4 py-3.5 overflow-x-auto text-center leading-normal [&_.katex-display]:m-0 [&_.katex]:text-[0.98rem] sm:[&_.katex]:text-[1.06rem]"
      // Safe: input comes exclusively from our trusted backend curriculum catalog, rendered via KaTeX
      dangerouslySetInnerHTML={{ __html: html }}
    />
  );
}
