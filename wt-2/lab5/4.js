const path = require("path")

let str = "folder//subfolder///file.txt"
if(path.isAbsolute(str))
    console.log(`${str} is an absolute path.`);
else
    console.log(`${str} is a relative path.`);
