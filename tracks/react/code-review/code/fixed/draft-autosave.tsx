import { useEffect, useState } from 'react';

export function Draft({ save }: { save: (text: string) => void }) {
  const [text, setText] = useState('');
  const [lastSaved, setLastSaved] = useState('');
  const [saved, setSaved] = useState(0);

  useEffect(() => {
    if (text === lastSaved) return;
    const timer = setTimeout(() => {
      save(text);
      setLastSaved(text);
      setSaved((count) => count + 1);
    }, 5000);
    return () => clearTimeout(timer);
  }, [text, lastSaved, save]);

  return (
    <div>
      <textarea aria-label="Draft" value={text} onChange={(e) => setText(e.target.value)} />
      <p>Saved: {saved}</p>
    </div>
  );
}
