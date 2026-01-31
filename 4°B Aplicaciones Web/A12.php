<?php
$data = file_get_contents("https://run.mocky.io/v3/a40dcb3b-0ecb-4ef8-979f-3b950d78ec3d");
 $notas = json_decode($data);
 //bucle para recorrer los elementos del array
 for ($i = 0; $i<count($notas); $i++){
?>
 <table border="4">
  <tr>
   <td>id </td>
   <td>
    <?php echo $notas[$i]->{'id'}; ?> 
   </td>
  </tr>
  <tr>
   <td>nombre </td>
   <td>
    <?php echo $notas[$i]->{'nombre'}; ?>
   </td>
  </tr>
  <tr>
   <td>edad </td>
   <td>
    <?php echo $notas[$i]->{'edad'}; ?>
   </td>
  </tr>
  <tr>
   <td>genero </td>
   <td>
    <?php echo $notas[$i]->{'genero'}; ?> 
   </td>
  </tr>
  <tr>
   <td>email </td>
   <td>
    <?php echo $notas[$i]->{'email'}; ?> 
   </td>
  </tr>
  <tr>
   <td>localidad </td>
   <td>
    <?php echo $notas[$i]->{'localidad'}; ?> 
   </td>
  </tr>
  <tr>
   <td>telefono </td>
   <td>
    <?php echo $notas[$i]->{'telefono'}; ?> 
   </td>
  </tr>
 </table><br />
<?php 
 }
?> 
</html>
