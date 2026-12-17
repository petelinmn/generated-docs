/** Solution to exercise 2. */
const parse = (line) => line.match(/^(?<date>\d{4}-\d{2}-\d{2}) (?<level>[A-Z]+) \[(?<tag>\w+)\] (?<msg>.*)$/)?.groups;
console.log({ ...parse('2024-05-17 ERROR [db] Connection lost') }, parse('garbage'));
