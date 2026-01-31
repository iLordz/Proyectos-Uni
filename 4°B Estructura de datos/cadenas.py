class alumno:
    def __init__(self,d):
        self.nombre=d
        self.next=None
    
    def getnombre(self):
        return self.nombre

class grupo_B:
    def __init__(self):
            self.elemento=None
    def insertar(self,d):
            n=self.contar
            if n== 0:
                self.iniciar
            else:
                self.continuar
                
    def continuar(self,d):
            a=alumno(d)
            a.next =self.elemento

    def mostrar(self):
        x=self.elemento
        while x!= None:
            print(x.getnombre())
            x=x.next

    def contar(self):
        x=self.elemento
        c=0
        while x!= None:
            c+=1
            x=x.next      
        return c  

    def eliminar(self,d):
        x=self.elemento
        if x.nombre==d:
            self.elemento= self.elemento.next
        y=x.next
        t=self.contar()
        for i in range(1,t):
            if y.nombre==d:
                x.next=y.next 
            else:
                x=1
                y=y.next

    def pop(self):
        self.elemento=self.elemento.next
    


x=grupo_B()
x.insertar("luis")
x.continuar("alberto")
x.continuar("jose")

print(x)