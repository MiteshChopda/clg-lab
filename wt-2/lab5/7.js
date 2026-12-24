const { log } = require("console")
const os = require("os")

log(`Total memory: ${(os.totalmem() / 1024 / 1024 / 1024).toFixed(2)} GB`)
log(`Free memory: ${(os.freemem() / 1024 / 1024 / 1024).toFixed(2)} GB`)