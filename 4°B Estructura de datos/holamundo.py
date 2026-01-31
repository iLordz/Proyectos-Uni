class holi:
    def contador(self,b):
        self.x=b
        return self.x
   
    def letras(self,b):
        cad="ayudame a psar y yo lo ayudo en as evaluciones jeje"
        letras=0
        b=len(cad)
        for a in range(b):
            if self.x [a+1] == "a" or self.x == "b" or self.x == "c" or self.x =="d" or self.x == "e"or self.x == "f" or self.x == "g" or self.x =="h" or self.x == "i"or self.x == "j" or self.x == "k" or self.x =="l" or self.x == "m"or self.x == "ñ" or self.x == "o" or self.x =="p" or self.x == "q"or self.x == "r" or self.x == "s" or self.x =="t" or self.x == "v"or self.x == "x"or self.x == "y" or self.x == "z":
                letras +=1
            else:
                letras=0
                return letras+1
            
print("cual letra dese buscar ",holi.letras())
print ("el numero de letras= ",letras())
            
    