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
  const [count, setCount] = useState(initial.length);
  const [text, setText] = useState('');

  function add(event: FormEvent) {
    event.preventDefault();
    items.push(text);
    setItems(items);
    setCount(items.length);
    setText('');
  }

  function remove(index: number) {
    setItems(items.filter((_, i) => i !== index));
  }

  return (
    <div>
      <form onSubmit={add}>
        <input aria-label="New item" value={text} onChange={(e) => setText(e.target.value)} />
        <button type="submit">Add</button>
      </form>
      <p>Items: {count}</p>
      <ul>
        {items.map((name, index) => (
          <Row key={index} name={name} onRemove={() => remove(index)} />
        ))}
      </ul>
    </div>
  );
}
