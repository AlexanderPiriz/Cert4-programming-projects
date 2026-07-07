
readFile = open("TestData.csv" ,"r")
 
#Set up empty lists (columns)
firstName = []
lastName = []
phoneNumber = []
emailAddress = []
 
#Extract the Lines
lines = readFile.read().splitlines()
 
#Loop through each line and extract columns (assign to lists)
for i in range(len(lines)):
    temp = lines[i].split(",")
    firstName.append(temp[0])
    lastName.append(temp[1])
    phoneNumber.append(temp[2])
    emailAddress.append(temp[3])
 
#Enter a Name (FirstName LastName)
fullName = input("Please enter a name (firstname lastname): ")
 
#Split the name into First and Last Name
temp = fullName.split(" ")
 
#Get name to check
firstNameToCheck = temp[0]
lastNameToCheck = temp[1]
inList = "No" #Assume name is not in the list
 
#Loop through each name
for i in range(len(firstName)):
    #Check firstname and last name
    if firstName[i] == firstNameToCheck and lastName[i] == lastNameToCheck:
        #Horay that person is in the list
        inList = "Yes"
        #I know your email address
        print(firstName[i] + " your email is " + emailAddress[i])
 
#More output to show we know that person is in the list
if inList == "Yes":
    print(firstNameToCheck + " " + lastNameToCheck +" is in the list")
else:
    print(firstNameToCheck + " " + lastNameToCheck +" is NOT in the list")
#Open / create file
writeFile = open("emailAddress.csv", "w")
 
#Write the data (loop)
for i in range(len(firstName)):
    writeFile.write(firstName[i] + " " + lastName[i] + "," + emailAddress[i] + "\n")
 
#Close file
writeFile.close()
