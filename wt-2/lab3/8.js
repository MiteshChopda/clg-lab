const student = {
    nm : "Nirav",
    er_no : 26010101602,
    address : "thailand",
    sem: 4
}

for(let key in student){
    console.log(`${key}: ${student[key]}`)
}