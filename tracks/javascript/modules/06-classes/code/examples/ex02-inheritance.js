/**
 * Example: extends, super, method overriding, new.target and abstract classes.
 *
 * Module: javascript/06-classes (advanced)
 * Run: node examples/ex02-inheritance.js
 */

class Shape {
  constructor() { if (new.target === Shape) throw new TypeError('abstract'); }
  describe() { return 'shape'; }
}
class Circle extends Shape {
  constructor(r) { super(); this.r = r; }
  describe() { return `${super.describe()} circle r=${this.r}`; }
}

try { new Shape(); } catch (e) { console.log(`${e.name}: ${e.message}`); }
const circle = new Circle(2);
console.log(circle.describe(), circle instanceof Shape);
console.log(Object.getPrototypeOf(Circle) === Shape, Object.getPrototypeOf(Circle.prototype) === Shape.prototype);
