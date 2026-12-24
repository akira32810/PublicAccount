

//ajax form submission

$(document).ready(function () {


    var count = 0;
    //make sure all departments are filled out
    $("#dataTable>tbody>tr>td>input[type='text']").each(function () {
        $("body").on("focusout","#dataTable>tbody>tr>td>input[type='text']",function() {
            if ($.trim($(this).val()) == "" || $.trim($(this).val()) == null) {
      
                $("#frmsubmitresult").html("<div style='font-weight: bold; color: red;'>Make sure all department fields are filled.</div>");
                count++;
            }

            else {
                $("#frmsubmitresult").html("");
                count = 0;
            }
        });

    });

    $("#btnSubmit").click(function (e) {

        $("frmsubmitresult").html("");

      //counter if more than 0 then  stop form from submitting
        if (count > 0) {
            e.preventDefault();
        }

    });




    //for createauth and edithAuthLookup User
    var sel = $('.sel');
    var options = $('.dvshowUser');

    var inputBox = $("#inSearchSystemUser");

    inputBox.focus(function () {
        $(this).val("");
  
    });
    //hide when focus out
    $(document).mousedown(function (e) {
            if (!sel.is(e.target) // if the target of the click isn't the container...
                && sel.has(e.target).length === 0) // ... nor a descendant of the container
            {
                sel.addClass('hide');
            }
    });


    $('body').on('click', '.dvshowUser>div', function (e) {
       
        e.stopPropagation();

        sel.addClass('hide');
       
        inputBox.val($(this).html());
        
        var lname = $(this).attr('id').split('||')[0];
        var fname = $(this).attr('id').split('||')[1];
        var jTitle = $(this).attr('id').split('||')[3];

        $("#Authorizer_LastName").val(lname);
        $("#Authorizer_FirstName").val(fname);
        $("#Authorizer_Title").val(jTitle);
        //alert(jTitle);


    });
})

function LookupUserShowHide() {

    

}


function BeginSubForm(e) {


    $("#frmsubmitresult").html("Loading....");
    $(".loadingModal").show();
}
//on success
function SuccessForm() {


    $("#frmsubmitresult").html("<div style='font-weight: bold; color: green;'>Data have been saved</div>");

    //if success change the dropdown division selected option text to match the text box for "edit Division

    $("#divitems option:selected").text($("#Division_DivisionName").val());

}

function SucessFormAuthCreate() {
    alert("Your data has been saved. You will now be redirected to the Lookup Screen.");

}

function FailFormAuthCreate() {
    alert("Data failed to save, please contact Administrator")
    
}

function FailForm() {
    $("#frmsubmitresult").html("<div style='font-weight: bold; color: red;'>Cannot save data, try again later.</div>");
  
}

function CompleteForm() {
    $(".loadingModal").hide();
}

/*------------------------*/