/** Solution to exercise 4. */
class Btn { constructor(l) { this.label = l; } click() { return this.label; } }
try { const { click } = new Btn('ok'); click(); } catch (e) { console.log(e.name + ': ' + e.message); }
class Btn2 { constructor(l) { this.label = l; } click = () => this.label; }
class Btn3 { constructor(l) { this.label = l; this.click = this.click.bind(this); } click() { return this.label; } }
console.log(new Btn2('ok').click.call(null), new Btn3('ok').click.call(null));
