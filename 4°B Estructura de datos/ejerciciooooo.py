def factorial(n):
    r=1
    if n==0:
        r=1
    else:
        for i in range (n,0, -1):
            r=r*i
        return r
    
print (factorial(10))

def imprimir(n):
    if n>0:
        print(n)
        imprimir(n-1)

imprimir(30)

def imprimir2(n):
    if n>0:
        imprimir2(n-1)
        print(n)
        
imprimir2(20)

"""def potencia(n):
    if n>0:"""
    

def fibonacci(n):
    a=1
    b=1
    if n==1:
        print ('0')
    elif n==2:
        print('0','1')
    else:
        print('0')
        print(a)
        print(b)
        for i in range(n-3):
            total= a + b
            b=a
            a=total 
            print(total)

fibonacci(8)

def menu_principal():
    opciones = {
        '1': ('Factorial', factorial),
        '2': ('Imprimir de arriba/abajo', imprimir),
        '3': ('Imprimir de abajo/arriba', imprimir2),
        '4': ('Fibonacci', fibonacci),
        '5': ('Salir', salir)

def salir():
    print('Saliendo')