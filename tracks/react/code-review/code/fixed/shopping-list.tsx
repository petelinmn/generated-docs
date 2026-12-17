import { type FormEvent, useState } from 'react';

function Row({ name, onRemove }: { name: string; onRemove: () => void }) {
  const [note, setNote] = useState('');
  return (
    <li>
      {name}
      <input aria-label={`Note for ${name}`} value={note} onChange={(e) => setNote(e.target.value)} />
      <button onClick={onRemove}>Remove {name}</button>
    </li>
  );
}

export function ShoppingList({ initial }: { initial: string[] }) {
  const [items, setItems] = useState(initial);
  const [text, setText] = useState('');

  function add(event: FormEvent) {
    event.preventDefault();
    const name = text.trim();
    if (name && !items.includes(name)) {
      setItems([...items, name]);
    }
    setText('');
  }

  function remove(name: string) {
    setItems(items.filter((item) => item !== name));
  }

  return (
    <div>
      <form onSubmit={add}>
        <input aria-label="New item" value={text} onChange={(e) => setText(e.target.value)} />
        <button type="submit">Add</button>
      </form>
      <p>Items: {items.length}</p>
      <ul>
        {items.map((name) => (
          <Row key={name} name={name} onRemove={() => remove(name)} />
        ))}
      </ul>
    </div>
  );
}
