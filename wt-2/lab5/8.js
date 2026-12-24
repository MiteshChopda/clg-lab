
const { log } = require("console")
const os = require("os")

log(`User ID: ${os.userInfo().uid}`)
log(`User Username: ${os.userInfo().username}`)
