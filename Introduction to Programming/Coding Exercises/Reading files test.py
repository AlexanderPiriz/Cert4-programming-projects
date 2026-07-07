#Open File
readFile = open("TestData.csv" , "r")

#Extract the Line
lines = readFile.read().splitlines()

for i in range(len):
    temp = lines[i].split(",")
    firstName.append(temp[0])
    lastName.append(temp[1])
    phoneNumber.append(temp[2])
    emailAddress.append(temp[3])
    
firstNameToCheck = "Timothy"
lastNameToCheck = "Lane"

print(len(firstName))
print(len())
print(len(firstName))

fistNametoCheck = "Leroy"
lastNameToCheck = "Perry"
inList = "No"




#loop through each name
for i in range(len(firstName)):
    if firstNmae[i] == firstNameToCheck:
       print("Hey there was a match detected")
    else:
       print("Does not exist in list")
         

#Set up empty lists (Columns)


#For each row
    #Get the columns


    #Assign each column to the lists
          
