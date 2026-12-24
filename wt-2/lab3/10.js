let nums = [1,2,3,4,5,6]

console.log("For each demo:");

nums.forEach(n=>{
    console.log("number is " + n);
})

let squares = nums.map(n => n*n)
console.log(`Squares of nums using map:`);
console.log(squares);

