const path = require("path");

const filename = path.resolve("main.js");
console.log("File name:", path.basename(filename));
console.log("File extention:", path.extname(filename));
