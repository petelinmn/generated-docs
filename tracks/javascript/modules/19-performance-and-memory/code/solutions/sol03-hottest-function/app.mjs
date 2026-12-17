function heavy() { let s = 0; for (let i = 0; i < 1e8; i++) s += i % 7; return s; }
function light() { return 1; }
light();
heavy();
