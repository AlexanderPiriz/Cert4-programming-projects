//alert("test") test link 

/* 
Name: Alexander Piriz
Date: 11/6/24
Purpose: Skills assesment 3
Version: 1.0
*/

//Variables for athletes name and height
let athleteName = [];
let athleteHeight = [];

function saveAthlete() {
    event.prenentDefault(); //Prevent form submission

    //Get name from form
    let insertName = document.getElementById("insertName").value;

    //get athlete height from form
    let insertHeight = document.getElementById("insertHeight").value;

    alert(athleteName.length);


    //store name/height to Array
    addAthlete(insertName, insertHeight); 

        //Generate log file
        generateLog();

        //Display "Success message" and clear form
        alert("Athlete Name successfully saved");
        document.getElementById("insertName").value = "";
        document.getElementById("insertHeight").value = "";
    }


    function addAthlete(name, height) {
        //Check the array size.. only add when < 5
        let checkSize = athletName.length;
        if (checkSize < 5)

            //insert into array

            athleteName.push(insertName);
        athleteHeight.push(insertHeight);
        return ("success");

        else(
            return ("error");




        }

        function getIndexFromName(findname) {

            //Check against the Array - Get the index of array
            let index = athleteName.indexOf(findName);

            return index;

        }


        function processTheIndex(action, index, findName) {
            if (index == -1) {
                alert("Error")

            } else {
                if (action == "DisplayName") {
                    //Display Mobile Number (based on the index)
                    alert(findName + "'s height is " + athleteHeight[index]);
                } else {
                    //Delete
                    athleteName.splice(index, 1);
                    athleteHeight.splice(index, 1);
                }
            }
        }


        function findAthlete() {
            event.preventDefault(); //Prevent form submission.

            let findName = document.getElementById("findName").value;
            let index = getIndexFromName(findName);

            processTheIndex("DisplayAthlete", index, findName);
        }

        function removeAthlete() {
            event.preventDefault(); //Prevent form submission.

            let findName = document.getElementById("findName").value;
            let index = getIndexFromName(findName);

            //If index was found - delete
            processTheIndex("DeleteAthlete", index, findName);

            generateLog();

        }