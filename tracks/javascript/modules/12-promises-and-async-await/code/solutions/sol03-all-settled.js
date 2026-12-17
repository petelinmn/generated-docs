/** Solution to exercise 3. */
const sleep = (ms, v) => new Promise((r) => setTimeout(r, ms, v));
const jobs = [sleep(2, 'a'), Promise.reject(new Error('bad')), sleep(1, 'c')];
const res = await Promise.allSettled(jobs);
console.log(res.filter((r) => r.status === 'fulfilled').map((r) => r.value), res.filter((r) => r.status === 'rejected').map((r) => r.reason.message));
