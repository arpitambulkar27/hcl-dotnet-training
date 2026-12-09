let form = document.getElementById("loginForm");
let result = document.getElementById("result");

form.addEventListener("submit",(event)=>{
    event.preventDefault();
    let user = document.getElementById("name").value;

    if(user === ""){
        result.textContent = "Username can't be empty";
        result.style.color = "red";
    }else{
        result.textContent = "Welcome "+ user;
        result.style.color = "green";
    }
});