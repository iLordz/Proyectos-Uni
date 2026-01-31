<?php
include("php/bd.php");
session_start();
?>
<!DOCTYPE html>
<html lang="en">
<head>
<link rel="stylesheet" href="dise/port.css">
    <title>Document</title>
</head>
<body>
    <div class="contenedor">
        <div class="header">
            <img src="img\logo.png" height="150px" width="300px">
        </div>
        <div class="login">
            <form action="" method="post">
                <input type="text" name="nombre"placeholder="Nombre" required><br>
                <input type="password" name="contraseña"placeholder="contrasenia" required><br>
                 <input type="submit" value="Ingresar" name="btn_ingresar">
            </form>
        </div>
       <div class="login">
            <h2>Si no tienes una cuenta da click aqui</h2>
            <form action="Registro.html">
                <input type="submit" value="Registrar" name="btn_enviar"> 
            </form>
       </div>
       <div class="footer">
        <h2>Creadores</h2>
            <div class="creadores">
                    <li><p>Oscar Armando Escobar Rojas</p></li>
                    <li><p>Lizeth Fernada Lopez Delgado</p></li>
                    <li><p>Gabriela Amaro Flores</p></li>
                    <li><p>David Gaspar Romero</p></li>
            </div>
       </div>
    </div>
</body>
</html>
<?php
if(isset($_REQUEST["btn_ingresar"])){
    $nombre=$_REQUEST["nombre"];
    $contraseña=$_REQUEST["contraseña"];
    $sql=" SELECT * FROM registro WHERE nombre='$nombre' and contraseña='$contraseña'"; 
            try{
                $con = new mysqli(servidor,nombre,clave,bd);
                $res = $con->query($sql);
                $cant = mysqli_num_rows($res);
                if(isset($_COOKIE["block"."$nombre"])){   
                    echo "usuario $nombre  bloqueado por 1 min";
                }else{
                    if($cant==1){
                        $fila=$res->fetch_array(MYSQLI_NUM);
                        $nombre=$filas[0];
                        $rol=$filas[1];
                        header("location:central.html");
                        }else{
                            if(isset($_COOKIE["$nombre"])){
                                $cont=$_COOKIE["$nombre"];
                                $cont++;
                                setcookie($nombre,$cont,time()+ 120);
                                if($cont>=3){
                                    setcookie("block".$nombre,$cont,time()+60);                                          
                                }
                            } else{
                                setcookie($nombre,1,time()+120);
                            } 
                        }
                    }    
                }catch(exeption $ex){ 
             }                    
}                      
?>