
let contactName = [];
let contactPhone = [];


function saveContact(){
	
	event.preventDefault(); //Prevent form submission.
	
	//Get name from form
	let insertName = document.getElementById("insertName").value;

	//Get phone number from form
	let insertPhone = document.getElementById("insertPhone").value;
	
	
	//Store name/phone to Array
	alert(addContact(insertName, insertPhone));
	
	
	
	//Generate Log file
	generateLog();
	
	//Display "Success message" and clear form 

	document.getElementById("insertName").value = "";
	document.getElementById("insertPhone").value = "";
	
	document.getElementById("output").innerHTML = "Contact successfully saved";
	
}

function addContact(name, phone){
	
	//Check the array size.. only add when < 5
	let checkSize = contactName.length;
	if(checkSize < 5)
	{
		//Insert into array
	
	   contactName.push(name);
	   contactPhone.push(phone);
		return("Success");
	}
	else{
		return("error");
		
	}
	
}



function getIndexFromName(findName){
	//Check against the Array - Get the index of array
	let index = contactName.indexOf(findName);
	
	return index;
}

function processTheIndex(action, index, findName)
{
	if(index == -1)
	{
	   alert("Error")
	
	}
	else
	{
		if(action == "DisplayPhone")
		{
			//Display Mobile Number (based on the index)
			alert(findName + "'s number is " + contactPhone[index]);
		}
      else
		{
			//Delete
			contactName.splice(index, 1);
			contactPhone.splice(index, 1);
		}
   }
}


function findContact(){
	event.preventDefault(); //Prevent form submission.
	
	let findName = document.getElementById("findName").value;
	let index = getIndexFromName(findName);
	
	processTheIndex("DisplayPhone", index, findName);
}

function removeContact(){
	event.preventDefault(); //Prevent form submission.
	
	let findName = document.getElementById("findName").value;
	let index = getIndexFromName(findName);
	
	//If index was found - delete
   processTheIndex("DeleteContact", index, findName);
	
   generateLog();
	
}

function generateLog(){
	//Generate Log file
	console.log(contactName);
	console.log(contactPhone);
	
}