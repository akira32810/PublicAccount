$(document).ready(function () {

    var chkboxlengh = $(".chkboxPerm").length;
    
    var $tableBody = "";

    var removeVar = "";

    $("body").on('click','#addNew',function() {
        $tableBody = $("#dataTable");
        removeVar = "remove";

    });

    $("body").on('click','#addNewFiles',function () {
        $tableBody = $("#dataTableFiles");
        removeVar = "removeFiles";
    });


    var dataTableVar = "";

    $('body').on('click','.remove',function () {
        dataTableVar = "#dataTable";
    });

    $('body').on('click','.removeFiles',function () {
        dataTableVar = "#dataTableFiles";
    });
   

    //adding new row
    $("body").on('click', '#addNew, #addNewFiles', function (e) {
  
        e.preventDefault();

     
        var $trLast = $tableBody.find("tr:last");
        var $trNew = $trLast.clone();



        //find suffix for checkbox list

        

        //add delete button if row have data


  

        //add remove if form is being created new or doesn't have data
        $trNew.find("td:last").html("<a href='#' class='"+removeVar+"'>Remove</a>");

        //find  hidden id html and remove it, necessary to add in extra in edited form.
        $trNew.find('.tdhiddenid').html("");
        var count = 0;
        var countchckhidden = 0;
     
     
        $trNew.find('.clearPerm').val("");

     

        $.each($trNew.find('input:not([class="chkboxPerm"]), select[name$="DepartmentPick"], select[name$="DivisionPick"],input[type="checkbox"], .maindata_input'), function (i, val) {
         
            //replaced name
          //count suffix
            var suffix = $(this).attr("name").match(/\d+/);
            var oldN = $(this).attr('name');

            var newN = oldN.replace('[' + suffix + ']', '[' + (parseInt(suffix) + 1) + ']');
            //alert(suffix);
            //alert("oldN : " + oldN);
            //alert("newN:  " + newN);

                $(this).attr('name', newN);
            

            //replaced value
            //this get rid of all input with hidden value as well
           //   $(this).val('');

            //clear next dropdown box for department
                $(this).not("[name$='DivisionPick']").html("");
               // $('select[name$="DepartmentPick"]').html("");

            //clear checkbox tick
            $(this).prop('checked', false);

            //clear fileformatError if there are any.
            $(this).siblings('.dvFileFormatError').html('');

            //if you have another type then replace with default value
            $(this).removeClass("input-validation-error");

        });

        $trLast.after($trNew);

      
     
      //replace name of checkbox for increment name  
        $('.chkboxPerm').each(function () {
            
            if (count == chkboxlengh) {
                count = 0;
            }

            var suffixchkbox = $(this).attr("name").match(/\d+/);

            var oldN = $(this).attr('name');

            var newNChkbox = oldN.replace('[' + suffixchkbox + ']', '[' + (count) + ']');

    
            $(this).attr("name", newNChkbox);

            count++;
          
      
        });
        $('.chkboxPermHidden').each(function () {

            if (countchckhidden == chkboxlengh) {
                countchckhidden = 0;
            }
            
            var suffixchkbox = $(this).attr("name").match(/\d+/);

            var oldN = $(this).attr('name');

            var newNChkbox = oldN.replace('[' + suffixchkbox + ']', '[' + (countchckhidden) + ']');

    
            $(this).attr("name", newNChkbox);

            countchckhidden++;
          
      
        });



        //re-assign validation

        var form = $("#frmCH")
        .removeData("validator")
        .removeData("unobtrusiveValidation");
        $.validator.unobtrusive.parse(form);

    });


    //2. remove


    $("body").on("click", ".remove, .removeFiles", function (e) {
      
        e.preventDefault();
            $(this).parent().parent().remove();
         
            //reorganize name the box when remove so you can save data in loop correctly in create
            //due to extra tr from beginining, need to -1 to get 0 for first entry.
            var countarr = -1;
            $(dataTableVar+'>tbody>tr').each(function () {
       
                $('td>.maindata_input', this).each(function () {
                    var suffixInput = $(this).attr("name").match(/\d+/);
                    var oldN = $(this).attr('name');
                    var newReplace = oldN.replace('[' + suffixInput + ']', '[' + (countarr) + ']');

                    $(this).attr('name', newReplace);
                });
                countarr++;
   
            });

     

    });




});

function reorgAfterDelete() {
    alert("test");
}