<?php
include "conexion.php";

$Nombre=$_POST["Nombre"];
$Nombre_usuario=$_POST["Nombre_usuario"];
$correo=$_POST["correo"];
$contraseña=$_POST["contraseña"];
$confi_contra=$_POST["confi_contra"];

$insertar="INSERT INTO registro(Nombre,Nombre_usuario,correo,contraseña,confi_contra)
VALUES ('$Nombre','$Nombre_usuario','$correo','$contraseña','$confi_contra')";

$resultado = mysqli_query($conexion,$insertar);

if(!$resultado){
    
} else {
    
}

mysqli_close($conexion);

?>

