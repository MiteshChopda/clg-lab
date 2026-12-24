const os = require("os");

const cpus = os.cpus();

console.log("Number of cpucores:", cpus.length);
console.log("Models of cpu cores:");
cpus.forEach((e) => console.log(e.model));

console.log("Network interface details:");
const netInt = os.networkInterfaces();
// log(netInt.lo[0].netmask);

for (let intr in netInt) {
  console.log(`${intr}:`);
  netInt[intr].forEach((e) => console.log(e));
}
