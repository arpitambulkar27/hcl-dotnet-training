let btn = document.getElementById("btn");
let msg = document.getElementById("msg");

// btn.onclick = function(){
//     msg.textContent = "This change came after button was clicked";
// };

btn.addEventListener("click", () => {
  msg.textContent = "Hey there,button was clicked";
});

btn.addEventListener("click", () => {
  console.log("Button clicked");
});

let input = document.getElementById("input");

input.addEventListener("keyup",()=>{
    msg.textContent = input.value;
});
