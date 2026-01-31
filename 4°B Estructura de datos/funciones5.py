
def mostrar_menu(nombre, opciones):  
    print(f'# {nombre}. Seleccione una opción:')
    for clave in sorted(opciones):
        print(f' {clave}) {opciones[clave][0]}')

def leer_opcion(opciones):
    while (a := input('Opción: ')) not in opciones:
        print('Opción incorrecta, vuelva a intentarlo.')
    return a

def ejecutar_opcion(opcion, opciones):
    opciones[opcion][1]()

def generar_menu(nombre, opciones, opcion_salida):
    opcion = None
    while opcion != opcion_salida:
        mostrar_menu(nombre, opciones)
        opcion = leer_opcion(opciones)
        ejecutar_opcion(opcion, opciones)
        print()

def menu_principal():
    opciones = {
        '1': ('Número menor de una lista', funcion1),
        '2': ('Porcentaje de alumnos con una calificacion', funcion2),
        '3': ('Porcentaje de zonas de los votantes', funcion3),
        '4': ('Salir', funcionsalir)
    }
    generar_menu('Menú principal', opciones, '4')  
def funcion1():
    print('Ejecutando Ejercicio 1')
    lista=[]
    n=int(input("ingresa N cantidad de numeros"))
    for x in range(n):
        valor=int(input("Ingrese valor:"))
        lista.append(valor)
    menor=lista[0]
    posicion=0
    for x in range(1,n):
        if lista[x]<menor:
            menor=lista[x]
            posicion=x
    print("Lista completa")
    print(lista)
    print("Menor de la lista")
    print(menor)
    print("Posicion del menor en la lista")
    print(posicion)

        
def funcion2():
    print('Ejecutando Ejercicio 2')
    print("Ingrese el numero de aciertos de cada alumno")
    cali1 = 0
    cali2 = 0
    cali3 = 0
    cali4 = 0
    print("Para mostrar el porcentaje presione 0")
    cali = int(input('Su numero de aciertos es: '))
    while cali != 0:
        if cali < 50:
            cali1 += 1
        elif cali > 70 and cali<80:
            cali2 += 1
        elif cali>=50 and cali<=70:
            cali3+=1
        elif cali>=80 and cali<100:
            cali4+=1
        cali = int(input('Su numero de aciertos es: '))
        total_de_cali = cali1 + cali2 + cali3 + cali4
        califi = [cali1, cali2]
    print("Total de alumnos" + str(total_de_cali))
    print("El primer porcentaje pertenece a los alumnos con menos de 50 aciertos")
    print("El segundo porcentaje pertenece a los alumnos con más de 70 aciertos pero menos de 80")
    contador = 0
    for i in califi:
        contador += 1
        porcentaje = str(int((i/total_de_cali)*100)) + "%"
        print(porcentaje + " del total de los participantes.")
            
def funcion3():
    print ('Ejecutando Ejercicio 3')
    print("Ingresa el numero de tu zona para votar")
    print("Ingrese cero para conocer los porcentajes")
    print("1 Norte")
    print("2 Sur")
    print("3 Centro")
    voto1 = 0
    voto2 = 0
    voto3 = 0
    voto = int(input('Su zona es: '))
    while voto != 0:
        if voto == 1:
            voto1 += 1
        elif voto == 2:
            voto2 += 1
        elif voto == 3:
            voto3 += 1
        voto = int(input('Su zona es: '))
        total_de_votos = voto1 + voto2 + voto3
        zonas = [voto1, voto2, voto3]
    print("Total de personas por zona" + str(total_de_votos))
    contador = 0
    for i in zonas:
        contador += 1
        porcentaje = str(int((i/total_de_votos)*100)) + "%"
        print("La zona " + str(contador) + " obtuvo " + str(i) + " participantes, lo cual corresponden a un " + porcentaje + " del total de los participantes.")
def funcionsalir():
    print('Saliendo')

if __name__ == '__main__':
    menu_principal() # inicia con el menú principal
