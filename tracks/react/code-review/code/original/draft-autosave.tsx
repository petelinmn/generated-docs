import { useEffect, useState } from 'react';

export function Draft({ save }: { save: (text: string) => void }) {
  const [text, setText] = useState('');
  const [saved, setSaved] = useState(0);

  useEffect(() => {
    setInterval(() => {
      save(text);
      setSaved(saved + 1);
    }, 5000);
  }, []);

  return (
    <div>
      <textarea aria-label="Draft" value={text} onChange={(e) => setText(e.target.value)} />
      <p>Saved: {saved}</p>
    </div>
  );
}
