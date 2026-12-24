const { log } = require("console")
const os = require("os")

log(`os name: ${os.type()}`)
log(`os release: ${os.release()}`)
log(`os platform: ${os.platform()}`)
log(`os architecture: ${os.arch()}`)