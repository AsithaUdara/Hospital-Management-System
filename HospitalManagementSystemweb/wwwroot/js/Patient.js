
$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    DataTable = $('#patienttable').DataTable({
        "ajax": { url: '/admin/patient/getall' },
        "autoWidth": false,
        "columns": [
            { data: 'name' },
            { data: 'age' },
            { data: 'bloodGroup' },
            { data: 'gender' },
            { data: 'phone' },
            { data: 'emergencyContact' },
            { data: 'address' },
            {
                data: 'id',
                orderable: false,
                className: 'text-end text-nowrap',
                "render": function (data) {
                    return `<div class="btn-group btn-group-sm" role="group">
                    <a href="/admin/patient/edit?id=${data}" class="btn btn-primary">Edit</a>
                    <a href="/admin/patient/delete?id=${data}" class="btn btn-outline-danger">Delete</a>
                    </div>`;
                }
            }
        ]
    });
}
