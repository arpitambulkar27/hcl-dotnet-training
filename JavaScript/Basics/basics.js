// //var keyword
// var age = 25;
// console.log(age);

// age = 37;

// console.log(age);

// //let keyword

// let city = "nagpur";

// city = "pune";

// console.log(city);

// // ---------------------------------------------------
// //const keyword

// const country = "india";
// // country = "usa";

// console.log(country);

// //----------------------------------------------------

// let mobile = 12345;
// console.log(typeof(mobile));

//--------------------------------------------------

// let Name = "Arpit";
// let age = 22;
// let collegeName = "Shri Ramdeobaba College of Engineering and Management";

// console.log(Name);
// console.log(age);
// console.log(collegeName);

// let num = -1;
// if (num > 0) {
//   console.log("positive");
// } else {
//   console.log("negative");
// }

// for(let i = 10; i > 0; i--){
//    console.log(i);
// }


// let name = "rahul";

// console.log(`My name is ${name}`);

// let arr = [10,20];
// let [a,b] = arr;
// console.log(a);
// console.log(b);

// let user = {
//     name:"Arpit",
//     age:22,
// }

// let {name,age} = user;

// console.log(name);
// console.log(age);
// ------------------------------------------------

// let arr1 = [1,2,3];
// let arr2 = arr1;

// arr2.push(4);
// console.log(arr1);// this will contain changed values

//To ensure that values dont get change by refrences then we use (...arr1)

let arr1 = [1,2,3];
let arr2 = [...arr1];

arr2.push(4);
console.log(arr1);