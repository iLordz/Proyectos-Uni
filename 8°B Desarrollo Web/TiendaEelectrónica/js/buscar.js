var buscador=$("#tabla").DataTable();
$("#input-buscar").keyup(function(){
    buscador.search($(this).val()).draw();
    if($("#input-buscar").val()==""){
        $(".content-search").fadeOut(300);
    }else{
        $(".content-search").fadeIn(300);
    }
}

)
