function dibujarCanvas2()
{
    var canvas = document.getElementById("miCanvas");
    var context = canvas.getContext('2d');

    context.fillStyle= '#0FC2C0';
    //Se pueden pintar arcos (parte de una sircunferencia)
    //Se debe conocer el centro de la cirfunferencia, radio,
    //angulo inicial, angulo final
    //Los angulos deben ser en radianes, 360°=2pi 180°=pi

    //ARCO CON 1/4 DE CIRCUNFERENCIA

    var xc, c;
    xc = 100;

    for(c=1; c<=10; c++)
    {
        context.beginPath();
        context.arc(xc,300,60,0,2*Math.PI);
        context.stroke();
        xc=xc+30;
    } 
}

function pierdetiempo()
{
    var a, b;
    for(a=1; a<=10000; a++)
    {  
        for(b=1; b<=500; b++)
        {

        }
    }
}