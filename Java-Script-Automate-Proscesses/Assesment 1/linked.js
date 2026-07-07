/*
Name: Alexander Piriz
Purpose: Pizza order Form
Date: 30/5/2024
Version: 1.0
*/

alert("Test")


//Values for how many pizzas

let remainder = ""; // variable for remainder
let onePizza = 6.45; // price for one pizza
let totalOne = ""; // total price variable for one pizza
let twoPizzas = 12; //total price for two pizzas
let totalTwo = ""; //total price variable for two pizzas
let threePizzas = 14; //total price for three pizzas
let totalThree = ""; //total price variable for three pizzas




//Function adds number of pizzas then calculates deal price
function checkQuantity() {
    event.preventDefault(); //precent form submission
	let factor="";
	
	let quantity = parseInt(document.getElementById("quantity").value);

    if (quantity <= 0) { //if quantity is less than or zero display error mesage 
        alert("Please enter minimum of one pizza")
    }

    // checking if quantity is devisable by three	
    if (quantity > 3) {
         factor = parseInt(quantity / 3);
         remainder = quantity % 3;
    }
    var totalThree = factor * 14;


	// checking if remainder is devisable by two	
	if (remainder == 2) {
		remainder = totalTwo;
	}

	// checking if remainder is equal to one	
	if (remainder == 1) {
		remainder = 6.45;
	}
	onePizza = remainder;
	
	let totalCost = (totalThree + totalTwo + onePizza); //total cost variable
	let saving = (quantity * onePizza);
	let Savings = (saving - totalCost); //Price of total order at single price

	// Display in console
	console.log("Quantity:", quantity);
	console.log("Total Cost:", totalCost);
	console.log("Savings:", Savings);




}