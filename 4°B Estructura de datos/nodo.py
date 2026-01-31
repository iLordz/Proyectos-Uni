class nodo:
    def __init__(self, a):
        self.dato = a 
        self.siguiente = None
        
    def mostrar(self):
        return self.dato
    
    
x= nodo("Leonardo")
y= nodo("Nataly")
c= nodo("Alexis")
z=nodo("Carlos")
x.siguiente = y
y.siguiente = c
c.siguiente=z
    
#print(x.mostrar())
#print(x.siguiente.mostrar())
#print(x.siguiente.siguiente.mostrar()) 
#print(x.siguiente.siguiente.siguiente.mostrar()) #listas ligadas
cont=1
for i in range (cont, 5):
    print(x.mostrar())
    x.siguiente.mostrar=+1
