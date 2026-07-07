# import random
# 
# #Count how many 20's appear in this list
# counter = 0
# 
# for i in range(1000):
#     randomNumber = random.randint(1,100)
#     if randomNumber == 20:
#         counter += 1
#     print(randomNumber)
    
# print("There are ", counter,"20's in the list")
name = "ANdrew"

print(name[0])
print(len(name))
dCounter = 0
for i in range(len(name)):
    if name[i] == "d":
        dCounter += 1
print(dCounter)

