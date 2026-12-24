const os = require("os");

const uptimeSecond = os.uptime();

console.log(`Uptime in seconds: ${uptimeSecond}`);
console.log(`Uptime in hours: ${(uptimeSecond / 3600).toFixed(2)}`);
