/** Solution to exercise 4. */
const volume = (h, w, d) => h * w * d; // height is the first parameter
const volumeOfHeight10 = volume.bind(null, 10);
console.log(volumeOfHeight10(2, 3), volumeOfHeight10.length);
