$(function () {
    var $sideMenu = $(".sidebar");
    // breadcrumb
    var $breadNav = $('#breadNav');
    var $breadHeader = $('#breadHeader');
    var $arch = $sideMenu.find('a.active').last();
    var $ctitle = '';
    $breadHeader.html($arch.text() || $('title').text());
    $ctitle = $arch.text().trim();
    if ($ctitle) {
        $breadNav.prepend('<li class="breadcrumb-item active">' + $ctitle + '</li>');
    }
    while ($arch.length > 0) {
        var $li = $arch.parent('li').addClass('menu-open');
        $arch = $li.parent().prev().addClass('active');
        $ctitle = $arch.text().trim();
        if ($ctitle) {
            $breadNav.prepend('<li class="breadcrumb-item">' + $ctitle + '</li>');
        }
    }
    $breadNav.prepend('<li class="breadcrumb-item"><i class="fa fa-home"></i> 首页</li>');
});