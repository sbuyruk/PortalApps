<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> 
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %> 
<%@ Register Tagprefix="WebPartPages" Namespace="Microsoft.SharePoint.WebPartPages" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="EnvanterdenCikanTasinmazListesiWP.ascx.cs" Inherits="TBYS_WebParts.EnvanterdenCikanTasinmazListesiWP.EnvanterdenCikanTasinmazListesiWP" %>

<style type="text/css">
    #tbysCikanListe .tc-scroll { overflow-x: auto; clear: both; }
    #tbysCikanListe table { min-width: 960px; }
    #tbysCikanListe th { background: #f3f6f9; color: #40576e; }
    #tbysCikanListe td { vertical-align: middle; padding: 12px 10px; overflow-wrap: anywhere; }
    #tbysCikanListe .tc-main { cursor: pointer; }
    #tbysCikanListe .tc-main:hover > td,
    #tbysCikanListe .tc-open > td { background: #edf6ff; box-shadow: none; }
    #tbysCikanListe .tc-open > td:first-child { border-left: 3px solid #2174c5; }
    #tbysCikanListe .tc-selected > td { background: #fff4cf; box-shadow: none; }
    #tbysCikanListe .tc-id { min-width: 132px; white-space: nowrap; font-weight: 600; color: #075eb8; }
    #tbysCikanListe .tc-toggle {
        display: inline-flex; align-items: center; gap: 10px; text-align: left; color: inherit;
        font: inherit; padding: 0; border: 0; background: none; margin: 0; min-width: 0;
    }
    #tbysCikanListe .tc-toggle::before {
        content: '›'; display: inline-block; width: 28px; line-height: 28px; text-align: center;
        color: white; background: #075eb8; border-radius: 5px; font-size: 22px;
    }
    #tbysCikanListe .tc-toggle:focus-visible { outline: 2px solid #075eb8; outline-offset: 3px; }
    #tbysCikanListe .tc-open .tc-toggle::before { transform: rotate(90deg); }
    #tbysCikanListe small { display: block; font-size: .9em; font-weight: normal; color: #496075; }
    #tbysCikanListe .tc-child:not(.tc-selected) > td { background: #fcfdff; }
    #tbysCikanListe .tc-child .tc-id { position: relative; padding-left: 54px; }
    #tbysCikanListe .tc-child .tc-id::before {
        content: ''; position: absolute; left: 24px; top: -1px; height: 50%; width: 22px;
        border: solid #86acd1; border-width: 0 0 2px 2px; border-radius: 0 0 0 9px;
    }
    #tbysCikanListe .tc-child:not(.tc-last) .tc-id::after {
        content: ''; position: absolute; left: 24px; top: 35%; bottom: -1px; border-left: 2px solid #86acd1;
    }
    #tbysCikanListe summary { color: #075eb8; cursor: pointer; }
    #tbysCikanListe .tc-actions { white-space: nowrap; }
    #tbysCikanListe .tc-actions a { margin: 2px; }
    #tbysCikanListe .tc-links > td { background: #f6f9fc; padding: 18px; }
    #tbysCikanListe .tc-panel { display: flex; align-items: center; gap: 24px; }
    #tbysCikanListe .tc-panel strong { flex: 0 0 165px; }
    #tbysCikanListe .tc-map { position: relative; flex: 1; min-width: 0; }
    #tbysCikanListe .tc-node {
        display: inline-block; padding: 8px 12px; text-align: center; border: 1px solid #7eaada;
        border-radius: 6px; background: white; color: #075eb8; font-weight: 600; white-space: nowrap;
    }
    #tbysCikanListe .tc-origin { background: #075eb8; color: white; }
    #tbysCikanListe .tc-target { color: #096d63; border-color: #168277; }
    #tbysCikanListe .tc-map .tc-node {
        position: absolute; top: 0; transform: translateX(-50%); box-sizing: border-box;
        padding: 0 2px; line-height: 36px; overflow: hidden; text-overflow: ellipsis;
    }
    #tbysCikanListe .tc-arrow { position: absolute; top: 18px; border-bottom: 2px solid #457cad; }
    #tbysCikanListe .tc-bridge { top: 38px; border: solid #457cad; border-width: 0 2px 2px; border-radius: 0 0 8px 8px; }
    #tbysCikanListe .tc-arrow::after {
        content: ''; position: absolute; right: 0; top: -4px; border: 5px solid transparent; border-left: 8px solid #457cad; border-right: 0;
    }
    #tbysCikanListe .tc-bridge::after { top: 0; right: -6px; border: 5px solid transparent; border-bottom: 8px solid #457cad; border-top: 0; }
    #tbysCikanListe .tc-path { display: inline-block; margin: 4px 12px 4px 0; }
</style>

<script type="text/javascript">
    //excele export ettikten donup sonra kalmasın diye
    function setFormSubmitToFalse() {
        setTimeout(function () { _spFormOnSubmitCalled = false; }, 3000);
        return true;
    }

    function envanterdenCikanListeyiKur($, options) {
        var list = $('#tbysCikanListe table');
        var selected = options.selectedId;
        var escape = $.fn.dataTable.render.text().display;

        function card(id, state, label, css) {
            var url = options.cardUrl + '?DestinationApp=TD&SenderApp=STL&TasinmazId=' + id + '&EnvanterdeMi=' + state;
            return '<a class="' + css + '" href="' + escape(url) + '" target="_blank" rel="noopener">' + label + '</a>';
        }

        function actions(item) {
            var url = options.editUrl + '?EnvanterdeMi=0&DestinationApp=ECD&SenderApp=STL&TasinmazId=' + item.TasinmazId;
            return card(item.TasinmazId, 0, 'Taşınmaz', 'btn btn-sm btn-outline-info') +
                '<a class="btn btn-sm btn-outline-primary" href="' + escape(url) + '">Düzenle</a>';
        }

        function containsSelected(group) {
            return selected && group.some(function (item) { return item.TasinmazId === selected; });
        }

        function number(item, group) {
            var label = '#' + item.TasinmazId;
            if (item !== group[0]) return label + (item.IlkKaynak ? '<small>Diğer kaynak</small>' : '');
            if (group.length === 1 && !item.Hedefler.length) return label;
            var merged = group.some(function (other) { return other !== item && other.IlkKaynak; });
            var count = group.length > 1 ? (group.length - 1) + (merged ? ' ilişkili kayıt' : ' alt kayıt') :
                item.Hedefler.length + ' hedef';
            if (item.TasinmazId !== selected && containsSelected(group)) count += ' · Seçili #' + selected;
            return '<button type="button" class="tc-toggle" aria-expanded="false"><span>' + label +
                '<small>' + count + '</small></span></button>';
        }

        function locationText(item) {
            return [item.Ilce, item.Il].filter(Boolean).join(' / ');
        }

        function address(item, group) {
            var root = group[0];
            var same = item !== root && item.Adres === root.Adres && item.Il === root.Il &&
                item.Ilce === root.Ilce && item.KullanimSekli === root.KullanimSekli;
            var html = '';
            if (!same) {
                var detail = [locationText(item), item.KullanimSekli].filter(Boolean).join(' · ');
                html = '<b>' + escape(item.Adres) + '</b><small>' + escape(detail) + '</small>';
            }
            if (item.Aciklama) {
                var note = escape(item.Aciklama);
                html += same && item.Aciklama.length <= 140 ? note :
                    '<details><summary>Açıklama</summary>' + note + '</details>';
            }
            return html || '—';
        }

        function targets(item) {
            return item.Hedefler.map(function (target) {
                return card(target.Id, target.EnvanterdeMi, '#' + target.Id, '');
            }).join(', ') || '—';
        }

        // A shared target has one node. Non-adjacent links run below the main line.
        function diagram(group) {
            var nodes = group.map(function (item) { return item.TasinmazId; });
            var states = {};
            var edges = [];
            group.forEach(function (item, from) {
                item.Hedefler.forEach(function (target) {
                    if (nodes.indexOf(target.Id) < 0) nodes.push(target.Id);
                    states[target.Id] = target.EnvanterdeMi;
                    edges.push({ from: from, to: nodes.indexOf(target.Id) });
                });
            });
            function node(id) {
                var css = states[id] === undefined ? ' tc-origin' : (states[id] ? ' tc-target' : '');
                return card(id, states[id] || 0, '#' + id, 'tc-node' + css);
            }

            var panel = $('<div class="tc-panel">').append('<strong>Taşınmaz bağlantıları<small>Kaynak → Hedef</small></strong>');
            // Large, branching or cyclic graphs are clearer as explicit source → target pairs.
            var bridges = edges.filter(function (edge) { return edge.to !== edge.from + 1; });
            if (nodes.length > 6 || bridges.length > 1 || edges.some(function (edge) { return edge.to <= edge.from; })) {
                var paths = $('<div>').appendTo(panel);
                edges.forEach(function (edge) {
                    paths.append('<span class="tc-path">' + node(nodes[edge.from]) + ' → ' + node(nodes[edge.to]) + '</span>');
                });
                return panel;
            }

            var map = $('<div class="tc-map">').height(bridges.length ? 74 : 38).appendTo(panel);
            var step = 100 / nodes.length;
            nodes.forEach(function (id, i) {
                $(node(id)).css({ left: (i + 0.5) * step + '%', width: step * 0.62 + '%' }).appendTo(map);
            });
            edges.forEach(function (edge) {
                var bridge = edge.to !== edge.from + 1;
                $('<span class="tc-arrow" aria-hidden="true">').toggleClass('tc-bridge', bridge).css({
                    left: (edge.from + (bridge ? 0.5 : 0.81)) * step + '%',
                    width: (edge.to - edge.from - (bridge ? 0 : 0.62)) * step + '%',
                    height: bridge ? 30 : 0
                }).appendTo(map);
            });
            return panel;
        }

        var fields = [
            { key: 'TasinmazId', title: 'T. No', display: number, css: 'tc-id', type: 'num' },
            { key: 'Adres', title: 'Adres / Açıklama', display: address, width: '26%' },
            { key: 'Bagisci', title: 'Bağışçı' },
            { key: 'BagisTarihi', title: 'Bağış tarihi', type: 'string' },
            { key: 'EnvanterdenCikmaYili', title: 'Çıkarma yılı' },
            { key: 'EnvanterdenCikmaSebebi', title: 'Çıkarma sebebi' },
            { key: 'Bolge', title: 'Bölge', hidden: true },
            { key: 'KullanimSekli', title: 'Kullanım şekli', hidden: true },
            { key: 'BagisYili', title: 'Bağış yılı', hidden: true },
            { key: 'Il', title: 'İl', hidden: true },
            { key: 'Ilce', title: 'İlçe', hidden: true },
            { key: 'Aciklama', title: 'Açıklama', hidden: true },
            { key: 'Hedefler', title: 'Hedef taşınmazlar', hidden: true, display: targets },
            { key: 'Islemler', title: 'İşlemler', display: actions, css: 'tc-actions' }
        ];

        function value(item, key) {
            if (key === 'Hedefler') return item.Hedefler.map(function (target) { return '#' + target.Id; }).join(', ');
            return String(item[key] || '');
        }

        function cell(item, group, field) {
            return field.display ? field.display(item, group) : escape(value(item, field.key)) || '—';
        }

        function column(field) {
            return {
                title: field.title, data: null, className: field.css || '', visible: !field.hidden,
                type: field.type || null, width: field.width || null,
                orderable: field.key !== 'Islemler', searchable: field.key !== 'Islemler',
                render: function (data, type, group) {
                    if (type === 'display') return cell(group[0], group, field);
                    if (type === 'filter') return group.map(function (item) {
                        return field.key === 'TasinmazId' ? '#' + item.TasinmazId : value(item, field.key);
                    }).join(' ');
                    var text = value(group[0], field.key);
                    if (type === 'sort' && field.key === 'BagisTarihi') return text.split(' / ')[0].split('.').reverse().join('');
                    return text;
                }
            };
        }

        function showDetails(row) {
            var group = row.data();
            var visible = table.columns(':visible').indexes().toArray();
            var rows = group.slice(1).map(function (item, i) {
                var tr = $('<tr class="tc-child">').toggleClass('tc-last', i === group.length - 2)
                    .toggleClass('tc-selected', item.TasinmazId === selected);
                visible.forEach(function (index) {
                    var field = fields[index];
                    $('<td>').addClass(field.css || '').html(cell(item, group, field)).appendTo(tr);
                });
                return tr[0];
            });
            var links = $('<tr class="tc-links">');
            $('<td>').attr('colspan', visible.length).append(diagram(group)).appendTo(links);
            rows.push(links[0]);
            row.child(rows).show();
        }

        // Export all members of the filtered groups, independently of expansion state.
        function exportButton(name) {
            function included(index) {
                return fields[index].key !== 'Islemler' && table.column(index).visible();
            }
            return {
                extend: name,
                exportOptions: {
                    columns: included,
                    customizeData: function (data) {
                        var columns = fields.filter(function (_, index) { return included(index); });
                        data.body = [];
                        table.rows({ search: 'applied', order: 'applied' }).data().each(function (group) {
                            group.forEach(function (item) {
                                data.body.push(columns.map(function (field) {
                                    var text = value(item, field.key);
                                    if (field.key === 'Adres') {
                                        text = [text, locationText(item), item.KullanimSekli, item.Aciklama].filter(Boolean).join(' · ');
                                    }
                                    if ((name === 'excel' || name === 'copy') && /^[=+@\-\t\r]/.test(text)) return "'" + text;
                                    return name === 'print' ? escape(text) : text;
                                }));
                            });
                        });
                    }
                }
            };
        }

        var table = list.DataTable({
            data: options.groups,
            columns: fields.map(column),
            order: [[0, 'asc']],
            language: { url: options.languageUrl, decimal: ',', thousands: '.' },
            dom: 'Bfr<"tc-scroll"t>ip',
            responsive: false,
            buttons: [
                exportButton('print'), exportButton('excel'), exportButton('pdf'), exportButton('copy'),
                'pageLength', { extend: 'colvis', columns: function (index) { return index !== 0; } }
            ],
            infoCallback: function (settings, start, end, max, total) {
                var count = 0;
                this.api().rows({ search: 'applied' }).data().each(function (group) { count += group.length; });
                return (total ? start + ' - ' + end + ' / ' : '') + total + ' grup · ' + count + ' taşınmaz kaydı';
            },
            createdRow: function (tr, group) {
                $(tr).toggleClass('tc-main', group.length > 1 || group[0].Hedefler.length > 0)
                    .toggleClass('tc-selected', group[0].TasinmazId === selected);
            },
            initComplete: function () {
                if (!selected) return;
                var api = this.api();
                var row = api.row(function (idx, group) { return containsSelected(group); });
                if (!row.any()) return;
                var position = api.rows({ order: 'applied', search: 'applied' }).indexes().toArray().indexOf(row.index());
                var length = api.page.len();
                if (position >= 0 && length > 0) api.page(Math.floor(position / length)).draw('page');
            }
        });

        list.on('click', 'tbody tr.tc-main', function (event) {
            if ($(event.target).closest('a, details').length) return;
            var row = table.row(this);
            var open = !row.child.isShown();
            if (open) showDetails(row);
            else row.child.remove();
            $(this).toggleClass('tc-open', open).find('.tc-toggle').attr('aria-expanded', String(open));
        });
        list.on('column-visibility.dt', function () {
            table.rows().every(function () {
                if (this.child.isShown()) showDetails(this);
            });
        });
    }
</script>
<div class="container-fluid px-0" id="tbysCikanListe">
    <div class="card shadow">
        <div class="card-header">
            <asp:LinkButton ID="CloseBtn" class="close" runat="server" OnClick="CloseBtn_Click">&times;</asp:LinkButton>
            <h3 class="mb-1">
                <asp:Label ID="TitleLbl" runat="server" CssClass="col-form-label text-danger fw-bold mb-1" Text="Envanterden Çıkan Taşınmaz Listesi "></asp:Label>
                <asp:Label ID="IdLbl" runat="server" CssClass="col-form-label text-white" Visible="false"></asp:Label>
                <asp:Label CssClass="col-form-label" ID="AdiLbl" runat="server"></asp:Label>
            </h3>
            <a href="/_layouts/15/TBYS_WebParts/Kilavuzlar/EnvanterdenCikarmaKilavuzu.pdf" target="_blank" rel="noopener noreferrer" title="Kılavuzu yeni sekmede aç">Envanterden çıkarma kılavuzu (PDF)</a>
        </div>
        <div class="card-body">
            <div class="form-group">
                <table id="CustomDataTable" class="table table-striped row-border" width="100%" aria-label="Envanterden çıkan taşınmazlar"></table>
            </div>
        </div>
        <div class="card-footer">
            <asp:LinkButton CssClass="btn btn-outline-success float-end" ID="ExcelBtn" ClientIDMode="Static" runat="server" Text="Excele Aktar" OnClick="ExcelBtn_Click" OnClientClick="javascript:setFormSubmitToFalse()" />
        </div>

    </div>
</div>
