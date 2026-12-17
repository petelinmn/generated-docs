/** Solution to exercise 1. */
class Rect {
  constructor(w, h) { this.w = w; this.h = h; }
  get area() { return this.w * this.h; }
  toString() { return `${this.w}×${this.h}`; }
}
const r = new Rect(3, 4);
console.log(r.area, `${r}`);
