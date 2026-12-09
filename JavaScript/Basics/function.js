function greet(){
    console.log("Hello Everyone");
}

// greet();

function atm(a,b){
    return a+b;
}

// let sum = atm(2,3);
// console.log(sum);


//Arrow function also called as lamda func.
// Can be written in one line, there is default return too, dont need curly braces also..only()
let square = (a)=>(a*a);


console.log(square(5));

let sum = (a,b)=> a+b;

console.log(sum(34,56));