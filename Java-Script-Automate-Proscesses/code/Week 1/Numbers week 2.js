[6:43 pm] Andrew Brown


//This function runs when submit button has been clicked

function formSubmit(){
 
	//Get form values

	let firstNumber = parseInt(document.getElementById("firstNumber").value);

   let secondNumber = parseInt(document.getElementById("secondNumber").value);

   console.log("firstNumber: " + firstNumber);

	console.log("secondNumber: " + secondNumber);

	let factor = parseInt(firstNumber / secondNumber);

	console.log("Factor: " + factor);

   let remainder = firstNumber % secondNumber;

	console.log("remainder: " + remainder);

	event.preventDefault(); //Prevent Form Submission

}