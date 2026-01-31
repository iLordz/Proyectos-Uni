#cadena que cuente caracteres especiales "_","-","@","?"
class caract_especiales:
    def __init__ (self, cad, a):
        self.cad=cad
        self.a=a
    
    def caracteres (self):
        contador=0
        for i in range (len(self.cad)):
            if self.cad[i]== " " or self.cad[i]=="-" or self.cad[i]=="_" or self.cad[i]=="@" or self.cad[i]=="?":
                contador+=1               
        return contador

x=input("Ingresa tu frase: ")
y=print("Tu frase tiene caracteres especiales")
ob=caract_especiales(x,y)
print("El caracater "  "está repetido", ob.caracteres(), "veces")