print("please enter your 5 marks below")

#read 5 inputs
mark1 = int(input("enter mark 1: "))
mark2 = int(input("enter mark 2: "))
mark3 = int(input("enter mark 3: "))
mark4 = int(input("enter mark 4: "))
mark5 = int(input("enter mark 5: "))

#create array/list with five marks
marksList = [mark1, mark2, mark3, mark4, mark5]

# Check if any mark is "N/A" or greater than 100
for mark in marksList:
    if mark == "N/A":
        print("Error: Please enter valid nemerical value.")
        exit()
    try:
        mark_value = int(mark)
        if mark_value >100:
            print(f"Error: Mark {mark_value} is greater than 100. Please endter a valid mark.")
            exit()
            
        
    except ValueError:
        print(f"Error: Invalid input \"{mark}\". Please enter a numeric mark.")
        exit()


           
        #convert marks to intagers
        marsList = [int(mark) for mark in marksList]
           
        #print the array/list
        print(marksList)

        #calculate the sum and average
        sumOfMarks = sum(marksList)
        averageOfMarks = sum(marksList)/5

        #display results
        print("The sum of your marks is: "+str(sumOfMarks))
        print("The average of your marks is: "+str(averageOfMarks))
