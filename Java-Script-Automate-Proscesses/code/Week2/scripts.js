alert("Hello World");

//This function runs when submit button has been clicked
function formSubmit(){

	//Get form values
	let firstNumber = parseInt(document.getElementById("firstNumber").value);
   let secondNumber = parseInt(document.getElementById("secondNumber").value);
	
	//Display numbers
   console.log("firstNumber: " + firstNumber);
	console.log("secondNumber: " + secondNumber);
   
	//Calculate and display factor
	let factor = parseInt(firstNumber / secondNumber);
	console.log("Factor: " + factor);
	
	//Calculate and display remainder
   let remainder = firstNumber % secondNumber;
	console.log("remainder: " + remainder);
	
	event.preventDefault(); //Prevent Form Submission
}