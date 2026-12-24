namespace Upmc.Automation.Domain.Data;

/// <summary>
/// Provides reusable JavaScript code snippets for client-side operations and checks,
/// such as Angular readiness, element interactivity, and viewport visibility, to support automated testing.
/// </summary>
public static class ClientSideScripts
{
    /// <summary>
    /// Tests whether angular is defined on a page.
    /// </summary>
    public const string AngularHasFinished = """
                                             var callback = arguments[arguments.length - 1];
                                             if (document.readyState !== 'complete') {
                                             	return callback(false); 
                                             } else {
                                             	try {
                                             		var el = document.querySelector('html');        
                                             		if (!window.angular) {
                                             			console.log('angular is not defined')
                                             		    return callback(true)
                                                     }
                                                     if (angular.getTestability) {
                                             			angular.getTestability(el).whenStable(function() {
                                             			    return callback(true)
                                                         });
                                                     } else {
                                                         if (angular.element(el).injector()) {
                                             			    var browser = angular.element(el).injector().get('$browser');
                                             				browser.notifyWhenNoOutstandingRequests(function() {
                                             					return callback(true) 
                                             				});
                                             			}			         
                                             			var testabilities = window.getAllAngularTestabilities(); 
                                             			var count = testabilities.length; 
                                             			var decrement = function() {
                                             				count--;         
                                             				if (count === 0) {
                                             					return callback(true)
                                             				}
                                             			};
                                             			testabilities.forEach(function(testability) {
                                             				testability.whenStable(decrement);
                                             			});
                                             		}
                                             	} catch (err) {
                                             	    return callback(true)
                                                 }
                                             };
                                             """;

    /// <summary>
    /// Test whether the specified element has size and width on a page
    /// </summary>
    public const string ElementIsInteractive = """
                                               return (function(element) {
                                               	function belongsToElement(subElement) {
                                               		return element == subElement || element.contains(subElement);
                                               	}
                                               	var rec = element.getBoundingClientRect();
                                               	var elementAtPosition1 = document.elementFromPoint(rec.left, rec.top);
                                               	var elementAtPosition2 = document.elementFromPoint(rec.left + rec.width / 2, rec.top + rec.height / 2);
                                               	var elementAtPosition3 = document.elementFromPoint(rec.left + rec.width / 3, rec.top + rec.height / 3);
                                               	return belongsToElement(elementAtPosition1) || belongsToElement(elementAtPosition2) || belongsToElement(elementAtPosition3);
                                               })(arguments[0]);
                                               """;

    /// <summary>
    /// Tests whether the angular global variable is present on a page.
    /// Retries in case the page is just loading slowly.
    /// </summary>
    public const string TestForAngular = """
                                         var asyncCallback = arguments[0];
                                         var callback = function(args) {
                                             setTimeout(function() {
                                                 asyncCallback(args);
                                             }, 0);
                                         };
                                         var isNg1 = false;
                                         var isNg2OrNewer = false;
                                         var check = function() {
                                             /* Figure out which version of angular we are waiting on */
                                             if (!isNg1 && !isNg2OrNewer) {            
                                                 if (window.angular && !(window.angular.version && window.angular.version.major > 1)) {
                                                     isNg1 = true;
                                                 } else if (window.getAllAngularTestabilities) {
                                                     isNg2OrNewer = true;
                                                 } else {
                                                     console.log('Angular is not defined')
                                                     return callback(0);
                                                 }
                                             }
                                             /* See if angular is ready */
                                             if (isNg1) {
                                                 if (window.angular) {
                                                     return callback(1);
                                                 }
                                             } else if (isNg2OrNewer) {
                                                 if (true /* ng2 has no resumeBootstrap() */) {
                                                     return callback(2);
                                                 }
                                             }
                                             /* Try again (or fail) */
                                             if (isNg1 && window.angular) {
                                                 throw new Error('angular never provided resumeBootstrap');
                                             } else {
                                                 console.log('Waiting for Ng2 or newer to load...')
                                                 window.setTimeout(function() {check()}, 1000);
                                             }
                                         };
                                         check();
                                         """;

    /// <summary>
    /// 
    /// </summary>
    public const string VisibleInViewport = """
                                            var el = arguments[0];
                                            var style = window.getComputedStyle(el);
                                            	
                                            if (
                                            	el.hasAttribute('hidden') || 
                                            	style.height == '0px' ||
                                            	style.display == 'none' ||
                                            	style.opacity == '0' || 
                                            	style.visibility == 'hidden' ||
                                            	style.clipPath == 'circle(0px at 50% 50%)' ||
                                            	style.transform == 'scale(0)'		
                                            ) {
                                            	return false;
                                            }
                                            
                                            var rect = el.getBoundingClientRect();  
                                            var left = rect.left;
                                            var top = rect.top;
                                            var startingPoint = document.elementFromPoint(left, top);
                                              	
                                            if (startingPoint != null && !el.isSameNode(startingPoint)) {
                                            	var zIndex = style.zIndex;
                                                var overlapping = window.getComputedStyle(startingPoint).zIndex;
                                                  	
                                            	if (Number(zIndex) < Number(overlapping)) {
                                            		return false;
                                            	}
                                            		
                                            	if (zIndex === '' && overlapping === '') {
                                            		/**
                                            			If two positioned elements overlap without a z-index specified, the element 
                                            			positioned last in the HTML code will be shown on top 
                                                    **/
                                            		if (el.compareDocumentPosition(startingPoint) & Node.DOCUMENT_POSITION_FOLLOWING) {
                                            			return false;
                                            		}
                                            	}
                                            }
                                            	
                                            return ( 
                                            	rect.top >= 0 && 
                                            	rect.left >= 0 && 
                                            	rect.bottom <= (window.innerHeight || document.documentElement.clientHeight) && 
                                            	rect.right <= (window.innerWidth || document.documentElement.clientWidth) 
                                            ); 
                                            """;
}
