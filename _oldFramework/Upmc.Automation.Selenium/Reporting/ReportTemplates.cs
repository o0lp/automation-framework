namespace Upmc.Automation.Selenium.Reporting;

internal static class ReportTemplates
{
    public static string AppendScreenShotTemplate(string screenShot) =>
        new StringBuilder()
            .Append($"<a href='{screenShot}' target='_blank' alt='ClickActions to open screenshot' title='ClickActions to open screenshot'>")
            .Append("<span class='glyphicon glyphicon-camera'></span>")
            .Append("</a> &nbsp;")
            .ToString();

    public static string BarChartDataTemplate(int passed, int failed, int inconclusive) => new StringBuilder()
        .Append("[ ['Browser', 'Passed',  { role: 'style' }, 'Failed',  { role: 'style' }, 'Inconclusive',  { role: 'style' } ],")
        .Append($"['', {passed}, 'green',  {failed}, 'red', {inconclusive}, 'orange' ] ]")
        .ToString();

    public static string BarChartTableTemplate(
        string assembly,
        int total,
        int passed,
        int failed,
        int inconclusive) =>
    new StringBuilder()
        .Append("<table class='table table-striped table-bordered table-condensed default'>")
        .Append("<tr><th colspan='5' style='text-align:center; background-color:#1B3F73; color:white'>Test Results</th></tr>")
        .Append("<tr><th style='text-align:center; background-color:#1B3F73; color:white; font-weight:bold'>Test Project</th>")
        .Append("<th style='text-align:center; background-color:#1B3F73; color:white; font-weight:bold'>Total</th>")
        .Append("<th style='text-align:center; background-color:#1B3F73; color:green'>Passed</th>")
        .Append("<th style='text-align:center; background-color:#1B3F73; color:red'>Failed</th>")
        .Append("<th style='text-align:center; background-color:#1B3F73; color:orange'>Inconclusive</th></tr>")
        .Append($"<tr><td style='text-align:center'>{assembly}</td>")
        .Append($"<td style='text-align:center'>{total}</td>")
        .Append($"<td style='text-align:center'>{passed}</td>")
        .Append($"<td style='text-align:center'>{failed}</td>")
        .Append($"<td style='text-align:center'>{inconclusive}</td></tr>")
        .Append("</table>")
        .ToString();

    public const string DetailedReportTemplate =
@"<!DOCTYPE html>
<html lang='en'>
    <head>
        <meta charset='utf-8'>
        <link href='http://netdna.bootstrapcdn.com/bootstrap/3.1.1/css/bootstrap.min.css' rel='stylesheet'>
        <title>Detailed Report</title>        
		<script src='http://code.jquery.com/jquery-1.11.0.min.js'></script>
		<script src='http://netdna.bootstrapcdn.com/bootstrap/3.1.1/js/bootstrap.min.js'></script>
        <style>
            html {
                overflow: -moz-scrollbars-vertical;
                /* Vertical Scroll bar always visible, to avoid flicker while collapse/expand */
                overflow-y: scroll;
            }

            .bigger-icon {
                transform: scale(3.0, 3.0);
                -ms-transform: scale(3.0, 3.0);
                /* IE 9 */
                -moz-transform: scale(3.0, 3.0);
                /* Firefox */
                -webkit-transform: scale(3.0, 3.0);
                /* Safari and Chrome */
                -o-transform: scale(3.0, 3.0);
                /* Opera */
            }

            .default {
                font-family: Courier New;
                font-size: 15px;
            }

            .Report-Scenario {
                padding: 12px;
                margin-bottom: 5px;
                background-color: #26466D;
                color: #fff;
                font-size: 90%;
                font-weight: bold;
                border: 1px solid #03242C;
                border-radius: 4px;
                font-family: Menlo, Monaco, Consolas, 'Courier New', monospace;
                cursor: pointer;
            }

            .Report-Step {
                padding: 12px;
                margin-bottom: 5px;
                background-color: #ddd;
                color: #000;
                font-size: 90%;
                font-weight: bold;
                border: 1px solid #bebebe;
                border-radius: 4px;
                font-family: Menlo, Monaco, Consolas, 'Courier New', monospace;
                cursor: pointer;
            }

            .Report-Action {
                padding: 12px;
                margin-bottom: 5px;
                background-color: #f7f7f9;
                color: #000;
                font-size: 90%;
                border: 1px solid #e1e1e8;
                border-radius: 4px;
                font-family: Menlo, Monaco, Consolas, 'Courier New', monospace;
            }

            .green {
                color: green;
            }

            .red {
                color: red;
            }

            .normal {
                color: black;
            }

            .brightgreen {
                color: lime;
            }

            .brightred {
                color: orangered;
            }

            .orange {
                color: orange;
            }

            .timestamp {
                color: #555;
            }
        </style>
        <script>
            $(function() {
                $('.Report-Scenario').click(function() {
                    $(this).parent().children('.wrapper').slideToggle();
                });
                $('.Report-Step').click(function() {
                    $(this).parent().children('.Report-Action').slideToggle();
                });
            });
        </script>
    </head>
    <body>
        <div class='container default'>
            <div class='darkbg' style='background-color:#771b61; color:#fff; min-height:100px; padding:20px; margin-bottom:5px; margin-top:5px; top:-40px;'>
                <div class='row'>
                    <div class='col-md-6'>
                        <b> Server: </b>{{SERVER}}
                        <br>
                        <b> Browser: </b>{{BROWSER}}
                        <br>
                        <b> Environment: </b>{{ENVIRONMENT}}
                    </div>
                    <div class='col-md-6'>
                        <b> Start: </b>{{EXECUTION_BEGIN}}
                        <br>
                        <b> End: </b>{{EXECUTION_END}}
                        <br>
                        <b> Duration: </b>{{EXECUTION_DURATION}}
                    </div>
                </div>
            </div>
        </div>
        <div class='container default'>
            <div class='darkbg' style='background-color:#771b61; color:#fff; min-height:60px; padding:20px; margin-bottom:5px; margin-top:5px; top:-20px;'>
            <!--div class='darkbg' style='background-color:#26466D; color:#fff; min-height:60px; padding:20px; margin-bottom:5px; margin-top:5px; top:-20px;'-->
                <div class='row'>
                    <div class='col-md-11'>
                        <b> {{TC_NAME}} </b>
                    </div>
                    <div class='col-md-1'>
                        <span class='{{STATUS_ICON}} bigger-icon' style='padding-left:10px;'></span>
                    </div>
                </div>
            </div>
        </div>
        <div class='container'>
            {{CONTENT}}
        </div>
    </body>
</html>";

    public const string SummaryReportTemplate =
@"<!DOCTYPE html>
<html lang='en'>
    <head>
        <meta charset='utf-8'>
        <link href='http://netdna.bootstrapcdn.com/bootstrap/3.1.1/css/bootstrap.min.css' rel='stylesheet'>
        <title>Summary Report</title>		
		<script src='http://code.jquery.com/jquery-1.11.0.min.js'></script>
		<script src='http://netdna.bootstrapcdn.com/bootstrap/3.1.1/js/bootstrap.min.js'></script>
        <style>
            html {
                overflow: -moz-scrollbars-vertical;
                overflow-y: scroll;
            }

            .bigger-icon {
                transform: scale(2.0, 2.0);
                -ms-transform: scale(2.0, 2.0);
                /* IE 9 */
                -moz-transform: scale(2.0, 2.0);
                /* Firefox */
                -webkit-transform: scale(2.0, 2.0);
                /* Safari and Chrome */
                -o-transform: scale(2.0, 2.0);
                /* Opera */
            }

            .default {
                font-family: Courier New;
                font-size: 15px;
            }

            .Report-Scenario {
                padding: 12px;
                margin-bottom: 5px;
                background-color: #26466D;
                color: #fff;
                font-size: 90%;
                font-weight: bold;
                border: 1px solid #03242C;
                border-radius: 4px;
                font-family: Menlo, Monaco, Consolas, 'Courier New', monospace;
                cursor: pointer;
            }

            .Report-Step {
                padding: 12px;
                margin-bottom: 5px;
                background-color: #ddd;
                color: #000;
                font-size: 90%;
                font-weight: bold;
                border: 1px solid #bebebe;
                border-radius: 4px;
                font-family: Menlo, Monaco, Consolas, 'Courier New', monospace;
                cursor: pointer;
            }

            .Report-Action {
                padding: 12px;
                margin-bottom: 5px;
                background-color: #f7f7f9;
                color: #000;
                font-size: 90%;
                border: 1px solid #e1e1e8;
                border-radius: 4px;
                font-family: Menlo, Monaco, Consolas, 'Courier New', monospace;
            }

            .green {
                color: green;
            }

            .red {
                color: red;
            }
            
            .normal {
                color: black;
            }

            .orange {
                color: orange;
            }
        </style>
        <style>
            #example thead th {
                background-color: #1B3F73;
                color: white;
                text-align: center;
            }

            #example tbody td:hover {
                cursor: pointer;
            }

            #example tbody td a {
                text-decoration: none;
                color: black;
            }
        </style>
    </head>
    <body>
        <div class='container default'>
            <div class='darkbg' style='background-color:#771b61; color:#fff; min-height:100px; padding:20px; margin-bottom:20px; margin-top:10px; top:-20px;'>
                <div class='row'>
                    <div class='col-md-6'>
                        <br>
                        <b> Server: </b> {{SERVER}}
                    </div>
                    <div class='col-md-6'>
                        <b> Start: </b> {{EXECUTION_BEGIN}}
                        <br>
                        <b> End: </b> {{EXECUTION_END}}
                        <br>
                        <b> Duration: </b> {{EXECUTION_DURATION}}
                    </div>
                </div>
            </div>
        </div>
        <div class='container'>
            <div class='col-md-6' style='padding-left:0px;'> {{BARCHART_TABLE}} </div>
            <div class='col-md-6'>
                <div id='barChart' style='height:200px; width:550px;'></div>
            </div>
        </div>
        <br>
        <div class='container'>
            <table id='example' class='table table-striped table-bordered table-condensed default table-hover'>
                <thead>
                    <tr>
                        <th>Sno.</th>
                        <th>Browser</th>
                        <th>Feature</th>
                        <th>Scenarios</th>
                        <th>Passed</th>
                        <th>Failed</th>
                        <th>Inconclusive</th>
                        <th>Result</th>
                    </tr>
                </thead>
                <tbody>{{CONTENT}}</tbody>
            </table>
        </div>
        <script src='https://www.google.com/jsapi'></script>
        <script>
            google.load('visualization', '1', {packages: ['corechart']});
            var barChartData = {{BARCHART_DATA}};
            google.setOnLoadCallback(drawVisualization);
            function drawVisualization() {                    
                var data = google.visualization.arrayToDataTable(barChartData);

		        var options = {
                    title: 'Status',
                    legend: {position: 'top', alignment:'center'},
                    vAxis: {title: 'Count'},
		            hAxis: {title: 'Defect Status'},
                    seriesType: 'bars',
                    colors: ['green', 'red', 'orange']
                };
       
                var chart = new google.visualization.ComboChart(document.getElementById('barChart'));
                chart.draw(data, options);
            }

            $('.detailed-report').click(function() {
                window.open($(this).data('url'), '_blank');
            });
        </script>
    </body>
</html>";
}