function dibujarCanvas()
{
    var canvas = document.getElementById("miCanvas");
    //Esto equivale a la asociacion del graphics en GDI
    //Es lo mismo que se conoce como Contexto gráfico
    var contexto = canvas.getContext('2d');

    //Color a utilizar para figuras rellenas
    contexto.fillStyle = '#008F8C';
    contexto.fillRect(0,0,canvas.width,canvas.height);


    contexto.fillStyle = 'red';
    contexto.fillRect(1, 1, 100, 50);

    //Figura con contorno
    //Si es un polígono, entonces se va formando linea por linea
    //Se comienza en el punto inicial con la función MoveTo



    //FIGURA ABIERTA SOLO CON PERÍMETRO
    //Indica una nueva forma o figura
    contexto.beginPath();
    //Se mueve al punto inicial
    contexto.moveTo(60,60);
    //La primer linea de la forma a dibujar
    contexto.lineTo(60,160);
    contexto.lineTo(160,160);
    //con esta función se indica que pinte la figura
    contexto.stroke();

    //FIGURA CERRADA CON RELLENO
    contexto.beginPath();
    //Punto inicial de la nueva forma
    contexto.moveTo(200,50);
    contexto.lineTo(200,150); //linea vertical
    contexto.lineTo(300,150); //linea horizontal 
    contexto.lineTo(400,100); //linea diagonal a la derecha
    contexto.fillStyle = 'blue';
    //ahora la función le indica que va a ser figura rellena
    contexto.fill();


    //FIGURA CERRADA SIN RELLENO
    contexto.beginPath();
    contexto.moveTo(50,200);
    contexto.lineTo(50,300); //Linea vertical
    contexto.lineTo(150,300); //Linea horizontal

    //esta funvion le indica que una el último punto con el primero
    contexto.closePath();
    contexto.stroke();
}