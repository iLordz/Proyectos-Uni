class alumno:
    def __init__(self,d):
        self.nombre=d
        self.next=None
    def getnombre(self):
        return self.nombre

class  grpo_b:
    def __init__(self):
        self.elemento=None
    def insertar(self,d):
        a=alumno(d)
        self.elemento=a
    def continuar(self,d):
        a=alumno(d)
        a.next=self.elemento
    def agregarfinal(self,name):
        a = alumno(name)
        x = self.elemento 
        while x !=None:
            x=x.next
        x.next=a

      
#def Conteo (self):
#t=len(self.Cade)
#v=0
#c=" "
#for i in range(0,t-1):
#if c==self.Cade[i]:
#v=v+1
#else:
#v=v
#return v+1