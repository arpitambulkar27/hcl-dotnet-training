// DOM = Document Object Model
// Think of html as a house then
// Rooms = elements(dispatchEvent,package,button)
// DOM = map of the house
// JS = remote control

// let heading = document.getElementById("title");

// heading.textContent = "Hello JavaScript"

// let btn = document.getElementById("btn");

// btn.onclick = function(){
//     console.log("Button was clicked");
// }

//Get element by id only gets you id therefore we use document.query selector

//Works if there is only one h1 on the page
document.querySelector("h1").innerText = "DOM Manipulation Started";

let para = document.querySelector(".info");

// para.textContent = "Paragraph is changed using query Selector."

let heading = document.getElementById("title");
let btn = document.querySelector("#btn");

btn.onclick = function () {
  heading.style.color = "yellow";
  heading.style.fontSize = "50px";
  document.body.style.backgroundColor = "green";
};

let head = document.querySelector("#js");

head.style.color = "white";
head.style.background = "black";
