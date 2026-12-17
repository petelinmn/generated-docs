/** Solution to exercise 3. */
class Shape { describe() { return 'shape'; } }
class Circle extends Shape {
  constructor(r) { super(); this.r = r; }
  describe() { return `${super.describe()} circle r=${this.r}`; }
}
console.log(new Circle(2).describe());
