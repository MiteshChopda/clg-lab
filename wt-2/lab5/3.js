const path = require("path")

let str = "//folder//subfolder///file.txt"

let p = path.normalize(str)
console.log(p)