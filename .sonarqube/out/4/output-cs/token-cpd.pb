˘
]D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\ScopedServices\ServiceRegistration.cs
	namespace 	!
ThresholdOptimization
 
.  
ScopedServices  .
;. /
public		 
static		 
class		 
ServiceRegistration		 '
{

 
[ 
SupportedOSPlatform 
( 
$str "
)" #
]# $
public 

static 
void 
RegisterAllServices *
(* +!
WebApplicationBuilder+ @
builderA H
)H I
{ %
ConfigurationRegistration !
.! "
Register" *
(* +
builder+ 2
)2 3
;3 4
var 
databaseAvailable 
=  
DatabaseRegistration  4
.4 5
Register5 =
(= >
builder> E
)E F
;F G 
DatabaseRegistration 
.  
RegisterRepositories 1
(1 2
builder2 9
,9 :
databaseAvailable; L
)L M
;M N'
SecurityServiceRegistration #
.# $
Register$ ,
(, -
builder- 4
,4 5
databaseAvailable6 G
)G H
;H I&
AuthenticationRegistration "
." #
Register# +
(+ ,
builder, 3
)3 4
;4 5'
BusinessServiceRegistration #
.# $
Register$ ,
(, -
builder- 4
)4 5
;5 6
} 
} ﬂ 
eD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\ScopedServices\SecurityServiceRegistration.cs
	namespace 	!
ThresholdOptimization
 
.  
ScopedServices  .
;. /
public 
static 
class '
SecurityServiceRegistration /
{ 
public 

static 
void 
Register 
(  !
WebApplicationBuilder  5
builder6 =
,= >
bool? C
databaseAvailableD U
)U V
{ 
builder 
. 
Services 
. 
	AddScoped "
<" #
ITokenService# 0
,0 1
TokenService2 >
>> ?
(? @
)@ A
;A B
if 

( 
databaseAvailable 
) 
{ 	 
RegisterWithDatabase  
(  !
builder! (
)( )
;) *
} 	
else 
{ 	#
RegisterWithoutDatabase #
(# $
builder$ +
)+ ,
;, -
} 	
} 
private   
static   
void    
RegisterWithDatabase   ,
(  , -!
WebApplicationBuilder  - B
builder  C J
)  J K
{!! 
builder"" 
."" 
Services"" 
."" 
	AddScoped"" "
<""" #
IPermissionService""# 5
>""5 6
(""6 7
sp""7 9
=>"": <
{## 	
var$$ 

repository$$ 
=$$ 
sp$$ 
.$$  
GetRequiredService$$  2
<$$2 3!
IPermissionRepository$$3 H
>$$H I
($$I J
)$$J K
;$$K L
var%% 
logger%% 
=%% 
sp%% 
.%% 
GetRequiredService%% .
<%%. /
ILogger%%/ 6
<%%6 7
PermissionService%%7 H
>%%H I
>%%I J
(%%J K
)%%K L
;%%L M
return&& 
new&& 
PermissionService&& (
(&&( )

repository&&) 3
,&&3 4
logger&&5 ;
)&&; <
;&&< =
}'' 	
)''	 

;''
 
builder)) 
.)) 
Services)) 
.)) 
	AddScoped)) "
<))" #
IRoleService))# /
,))/ 0
RoleService))1 <
>))< =
())= >
)))> ?
;))? @
builder** 
.** 
Services** 
.** 
	AddScoped** "
<**" #
IScreenService**# 1
,**1 2
ScreenService**3 @
>**@ A
(**A B
)**B C
;**C D
builder++ 
.++ 
Services++ 
.++ 
	AddScoped++ "
<++" #
IRoleScreenService++# 5
,++5 6
RoleScreenService++7 H
>++H I
(++I J
)++J K
;++K L
builder,, 
.,, 
Services,, 
.,, 
	AddScoped,, "
<,," #
DatabaseInitializer,,# 6
>,,6 7
(,,7 8
),,8 9
;,,9 :
}-- 
private// 
static// 
void// #
RegisterWithoutDatabase// /
(/// 0!
WebApplicationBuilder//0 E
builder//F M
)//M N
{00 
builder11 
.11 
Services11 
.11 
	AddScoped11 "
<11" #
IPermissionService11# 5
>115 6
(116 7
sp117 9
=>11: <
{22 	
var33 
logger33 
=33 
sp33 
.33 
GetRequiredService33 .
<33. /
ILogger33/ 6
<336 7
PermissionService337 H
>33H I
>33I J
(33J K
)33K L
;33L M
return44 
new44 
PermissionService44 (
(44( )
null44) -
,44- .
logger44/ 5
)445 6
;446 7
}55 	
)55	 

;55
 
}66 
}77 ∞
^D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\ScopedServices\DatabaseRegistration.cs
	namespace

 	!
ThresholdOptimization


 
.

  
ScopedServices

  .
;

. /
public 
static 
class  
DatabaseRegistration (
{ 
[ 
SupportedOSPlatform 
( 
$str "
)" #
]# $
public 

static 
bool 
Register 
(  !
WebApplicationBuilder  5
builder6 =
)= >
{ 
var 
rawConnectionString 
=  !
builder" )
.) *
Configuration* 7
[7 8
$str8 ]
]] ^
;^ _
if 

( 
string 
. 
IsNullOrWhiteSpace %
(% &
rawConnectionString& 9
)9 :
): ;
{ 	
Log 
. 
Warning 
( 
$str q
)q r
;r s
return 
false 
; 
} 	
try   
{!! 	
var"" 
connectionString""  
=""! ""
ConnectionStringHelper""# 9
.""9 :#
DecryptConnectionString"": Q
(""Q R
rawConnectionString""R e
)""e f
;""f g
builder## 
.## 
Services## 
.## 
AddDbContext## )
<##) *
SecurityDbContext##* ;
>##; <
(##< =
options##= D
=>##E G
options$$ 
.$$ 
UseSqlServer$$ $
($$$ %
connectionString$$% 5
)$$5 6
)$$6 7
;$$7 8
Log%% 
.%% 
Information%% 
(%% 
$str%% p
)%%p q
;%%q r
return&& 
true&& 
;&& 
}'' 	
catch(( 
((( 
	Exception(( 
ex(( 
)(( 
{)) 	
Log** 
.** 
Error** 
(** 
ex** 
,** 
$str** h
)**h i
;**i j
return++ 
false++ 
;++ 
},, 	
}-- 
public22 

static22 
void22  
RegisterRepositories22 +
(22+ ,!
WebApplicationBuilder22, A
builder22B I
,22I J
bool22K O
databaseAvailable22P a
)22a b
{33 
if44 

(44 
!44 
databaseAvailable44 
)44 
{55 	
return66 
;66 
}77 	
builder99 
.99 
Services99 
.99 
	AddScoped99 "
<99" #
IRoleRepository99# 2
,992 3
RoleRepository994 B
>99B C
(99C D
)99D E
;99E F
builder:: 
.:: 
Services:: 
.:: 
	AddScoped:: "
<::" #
IScreenRepository::# 4
,::4 5
ScreenRepository::6 F
>::F G
(::G H
)::H I
;::I J
builder;; 
.;; 
Services;; 
.;; 
	AddScoped;; "
<;;" #!
IPermissionRepository;;# 8
,;;8 9 
PermissionRepository;;: N
>;;N O
(;;O P
);;P Q
;;;Q R
}<< 
}== ¸
cD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\ScopedServices\ConfigurationRegistration.cs
	namespace 	!
ThresholdOptimization
 
.  
ScopedServices  .
;. /
public

 
static

 
class

 %
ConfigurationRegistration

 -
{ 
public 

static 
void 
Register 
(  !
WebApplicationBuilder  5
builder6 =
)= >
{ 
builder 
. 
Services 
. 
AddAntiforgery '
(' (
options( /
=>0 2
{ 	
options 
. 

HeaderName 
=  
$str! ;
;; <
} 	
)	 

;
 
builder 
. 
Services 
. #
AddControllersWithViews 0
(0 1
options1 8
=>9 ;
{ 	
options 
. 
Filters 
. 
Add 
(  
new  #1
%AutoValidateAntiforgeryTokenAttribute$ I
(I J
)J K
)K L
;L M
} 	
)	 

;
 
builder 
. 
Services 
. 
	Configure "
<" #
ComponentSettings# 4
>4 5
(5 6
builder6 =
.= >
Configuration> K
.K L

GetSectionL V
(V W
$strW j
)j k
)k l
;l m
} 
} ≤
eD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\ScopedServices\BusinessServiceRegistration.cs
	namespace 	!
ThresholdOptimization
 
.  
ScopedServices  .
;. /
public 
static 
class '
BusinessServiceRegistration /
{ 
public 

static 
void 
Register 
(  !
WebApplicationBuilder  5
builder6 =
)= >
{  
RegisterCoreServices 
( 
builder $
)$ %
;% &%
RegisterThresholdServices !
(! "
builder" )
)) *
;* +
} 
private 
static 
void  
RegisterCoreServices ,
(, -!
WebApplicationBuilder- B
builderC J
)J K
{ 
builder 
. 
Services 
. 
	AddScoped "
<" #
IFileService# /
,/ 0
FileService1 <
>< =
(= >
)> ?
;? @
builder 
. 
Services 
. 
	AddScoped "
<" #!
IConfigurationService# 8
,8 9 
ConfigurationService: N
>N O
(O P
)P Q
;Q R
builder 
. 
Services 
. 
	AddScoped "
<" #
IExcelService# 0
,0 1
ExcelService2 >
>> ?
(? @
)@ A
;A B
builder 
. 
Services 
. 
	AddScoped "
<" ##
IThresholdHelperService# :
,: ;"
ThresholdHelperService< R
>R S
(S T
)T U
;U V
builder 
. 
Services 
. 
	AddScoped "
<" #
IWhatIfService# 1
,1 2
WhatIfService3 @
>@ A
(A B
)B C
;C D
builder 
. 
Services 
. 
	AddScoped "
<" #
IBatchFileService# 4
,4 5
BatchFileService6 F
>F G
(G H
)H I
;I J
builder 
. 
Services 
. 
	AddScoped "
<" #
IKwdService# .
,. /

KwdService0 :
>: ;
(; <
)< =
;= >
} 
private!! 
static!! 
void!! %
RegisterThresholdServices!! 1
(!!1 2!
WebApplicationBuilder!!2 G
builder!!H O
)!!O P
{"" 
builder## 
.## 
Services## 
.## 
	AddScoped## "
<##" #!
IThresholdGridService### 8
,##8 9 
ThresholdGridService##: N
>##N O
(##O P
)##P Q
;##Q R
builder$$ 
.$$ 
Services$$ 
.$$ 
	AddScoped$$ "
<$$" ##
IThresholdExportService$$# :
,$$: ;"
ThresholdExportService$$< R
>$$R S
($$S T
)$$T U
;$$U V
builder%% 
.%% 
Services%% 
.%% 
	AddScoped%% "
<%%" #
IOptimizerService%%# 4
,%%4 5
OptimizerService%%6 F
>%%F G
(%%G H
)%%H I
;%%I J
builder&& 
.&& 
Services&& 
.&& 
	AddScoped&& "
<&&" #
ICorrelationService&&# 6
,&&6 7
CorrelationService&&8 J
>&&J K
(&&K L
)&&L M
;&&M N
}'' 
}(( Ù&
jD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\ScopedServices\AuthorizationPolicyConfiguration.cs
	namespace 	!
ThresholdOptimization
 
.  
ScopedServices  .
;. /
public

 
static

 
class

 ,
 AuthorizationPolicyConfiguration

 4
{ 
public 

static 
void 
ConfigurePolicies (
(( ) 
AuthorizationBuilder) = 
authorizationBuilder> R
,R S
stringT Z%
tokenAuthenticationScheme[ t
)t u
{ 
AddBasePolicy 
(  
authorizationBuilder *
,* +%
tokenAuthenticationScheme, E
)E F
;F G#
AddScreenAccessPolicies 
(   
authorizationBuilder  4
,4 5%
tokenAuthenticationScheme6 O
)O P
;P Q
} 
private 
static 
void 
AddBasePolicy %
(% & 
AuthorizationBuilder& : 
authorizationBuilder; O
,O P
stringQ W%
tokenAuthenticationSchemeX q
)q r
{  
authorizationBuilder 
. 
	AddPolicy &
(& '
PolicyConstants' 6
.6 7

BasePolicy7 A
,A B
policyC I
=>J L
{ 	
policy 
. !
AuthenticationSchemes (
.( )
Add) ,
(, -%
tokenAuthenticationScheme- F
)F G
;G H
policy 
. $
RequireAuthenticatedUser +
(+ ,
), -
;- .
} 	
)	 

;
 
} 
private 
static 
void #
AddScreenAccessPolicies /
(/ 0 
AuthorizationBuilder0 D 
authorizationBuilderE Y
,Y Z
string[ a%
tokenAuthenticationSchemeb {
){ |
{ !
AddScreenAccessPolicy   
(    
authorizationBuilder   2
,  2 3%
tokenAuthenticationScheme  4 M
,  M N
PolicyConstants  O ^
.  ^ _'
ThresholdOptimizationPolicy  _ z
,  z { 
ScreenNameConstants	  | è
.
  è ê#
ThresholdOptimization
  ê •
)
  • ¶
;
  ¶ ß!
AddScreenAccessPolicy!! 
(!!  
authorizationBuilder!! 2
,!!2 3%
tokenAuthenticationScheme!!4 M
,!!M N
PolicyConstants!!O ^
.!!^ _
DataExplorerPolicy!!_ q
,!!q r 
ScreenNameConstants	!!s Ü
.
!!Ü á
DataExplorer
!!á ì
)
!!ì î
;
!!î ï!
AddScreenAccessPolicy"" 
(""  
authorizationBuilder"" 2
,""2 3%
tokenAuthenticationScheme""4 M
,""M N
PolicyConstants""O ^
.""^ _
RolesPolicy""_ j
,""j k
ScreenNameConstants""l 
.	"" Ä
Roles
""Ä Ö
)
""Ö Ü
;
""Ü á!
AddScreenAccessPolicy## 
(##  
authorizationBuilder## 2
,##2 3%
tokenAuthenticationScheme##4 M
,##M N
PolicyConstants##O ^
.##^ _
ScreensPolicy##_ l
,##l m 
ScreenNameConstants	##n Å
.
##Å Ç
Screens
##Ç â
)
##â ä
;
##ä ã!
AddScreenAccessPolicy$$ 
($$  
authorizationBuilder$$ 2
,$$2 3%
tokenAuthenticationScheme$$4 M
,$$M N
PolicyConstants$$O ^
.$$^ _
RoleAccessPolicy$$_ o
,$$o p 
ScreenNameConstants	$$q Ñ
.
$$Ñ Ö

RoleAccess
$$Ö è
)
$$è ê
;
$$ê ë
}%% 
private'' 
static'' 
void'' !
AddScreenAccessPolicy'' -
(''- . 
AuthorizationBuilder''. B 
authorizationBuilder''C W
,''W X
string''Y _%
tokenAuthenticationScheme''` y
,''y z
string	''{ Å

policyName
''Ç å
,
''å ç
string
''é î

screenName
''ï ü
)
''ü †
{((  
authorizationBuilder)) 
.)) 
	AddPolicy)) &
())& '

policyName))' 1
,))1 2
policy))3 9
=>)): <
{** 	
policy++ 
.++ !
AuthenticationSchemes++ (
.++( )
Add++) ,
(++, -%
tokenAuthenticationScheme++- F
)++F G
;++G H
policy,, 
.,, 
Requirements,, 
.,,  
Add,,  #
(,,# $
new,,$ '#
ScreenAccessRequirement,,( ?
(,,? @

screenName,,@ J
),,J K
),,K L
;,,L M
}-- 	
)--	 

;--
 
}.. 
}// Ã
dD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\ScopedServices\AuthenticationRegistration.cs
	namespace 	!
ThresholdOptimization
 
.  
ScopedServices  .
;. /
public 
static 
class &
AuthenticationRegistration .
{ 
private 
const 
string %
TokenAuthenticationScheme 2
=3 4
$str5 J
;J K
public 

static 
void 
Register 
(  !
WebApplicationBuilder  5
builder6 =
)= >
{ "
RegisterAuthentication 
( 
builder &
)& '
;' (!
RegisterAuthorization 
( 
builder %
)% &
;& '
} 
private 
static 
void "
RegisterAuthentication .
(. /!
WebApplicationBuilder/ D
builderE L
)L M
{ 
builder 
. 
Services 
. 
AddAuthentication *
(* +%
TokenAuthenticationScheme+ D
)D E
. 
	AddScheme 
< &
TokenAuthenticationOptions 1
,1 2&
TokenAuthenticationHandler3 M
>M N
(N O%
TokenAuthenticationScheme )
,) *
options 
=> 
{ 
} 
) 
;  
} 
private   
static   
void   !
RegisterAuthorization   -
(  - .!
WebApplicationBuilder  . C
builder  D K
)  K L
{!! 
var""  
authorizationBuilder""  
=""! "
builder""# *
.""* +
Services""+ 3
.""3 4#
AddAuthorizationBuilder""4 K
(""K L
)""L M
;""M N,
 AuthorizationPolicyConfiguration## (
.##( )
ConfigurePolicies##) :
(##: ; 
authorizationBuilder##; O
,##O P%
TokenAuthenticationScheme##Q j
)##j k
;##k l
builder%% 
.%% 
Services%% 
.%% 
	AddScoped%% "
<%%" #!
IAuthorizationHandler%%# 8
,%%8 9
ScreenAccessHandler%%: M
>%%M N
(%%N O
)%%O P
;%%P Q
}&& 
}'' …è
BD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Program.cs
if 
( 
! 
OperatingSystem 
. 
	IsWindows 
( 
)  
)  !
{ 
throw 	
new
 )
PlatformNotSupportedException +
(+ ,
$str, a
)a b
;b c
} 
await 
AppBootstrap 
. 
RunAsync 
( 
args  
)  !
;! "
	namespace 	!
ThresholdOptimization
 
.  
	Bootstrap  )
{ 
internal 
static 
class 
AppBootstrap &
{ 
[## 
SupportedOSPlatform## 
(## 
$str## "
)##" #
]### $
public$$ 

static$$ 
async$$ 
Task$$ 
RunAsync$$ %
($$% &
string$$& ,
[$$, -
]$$- .
args$$/ 3
)$$3 4
{%% %
InitializeBootstrapLogger&& !
(&&! "
)&&" #
;&&# $
try(( 
{)) 	
await** 
RunApplicationAsync** %
(**% &
args**& *
)*** +
;**+ ,
}++ 	
finally,, 
{-- 	
Log.. 
... 
Information.. 
(.. 
$str.. 0
)..0 1
;..1 2
await// 
Log// 
.// 
CloseAndFlushAsync// (
(//( )
)//) *
;//* +
}00 	
}11 
private88 
static88 
void88 %
InitializeBootstrapLogger88 1
(881 2
)882 3
{99 
var:: 
bootstrapConfig:: 
=:: 
new:: ! 
ConfigurationBuilder::" 6
(::6 7
)::7 8
.;; 
SetBasePath;; 
(;; 
	AppDomain;; "
.;;" #
CurrentDomain;;# 0
.;;0 1
BaseDirectory;;1 >
);;> ?
.<< 
AddJsonFile<< 
(<< 
$str<< +
,<<+ ,
optional<<- 5
:<<5 6
false<<7 <
,<<< =
reloadOnChange<<> L
:<<L M
true<<N R
)<<R S
.== 
Build== 
(== 
)== 
;== 
var?? 
bootstrapLogPath?? 
=?? 
bootstrapConfig?? .
[??. /
$str??/ <
]??< =
????> @
Path??A E
.??E F
Combine??F M
(??M N

AppContext??N X
.??X Y
BaseDirectory??Y f
,??f g
$str??h n
)??n o
;??o p
var@@  
bootstrapLogFilePath@@  
=@@! "
Path@@# '
.@@' (
Combine@@( /
(@@/ 0
bootstrapLogPath@@0 @
,@@@ A
$str@@B b
)@@b c
;@@c d$
EnsureLogDirectoryExistsBB  
(BB  !
bootstrapLogPathBB! 1
)BB1 2
;BB2 3
LogDD 
.DD 
LoggerDD 
=DD 
newDD 
LoggerConfigurationDD ,
(DD, -
)DD- .
.EE 
MinimumLevelEE 
.EE 
InformationEE %
(EE% &
)EE& '
.FF 
MinimumLevelFF 
.FF 
OverrideFF "
(FF" #
$strFF# 9
,FF9 :
LogEventLevelFF; H
.FFH I
WarningFFI P
)FFP Q
.GG 
WriteToGG 
.GG 
ConsoleGG 
(GG 
)GG 
.HH 
WriteToHH 
.HH 
FileHH 
(HH 
pathII 
:II  
bootstrapLogFilePathII *
,II* +
rollingIntervalJJ 
:JJ  
RollingIntervalJJ! 0
.JJ0 1
DayJJ1 4
,JJ4 5"
retainedFileCountLimitKK &
:KK& '
$numKK( *
,KK* +
outputTemplateLL 
:LL 
$str	LL  â
)
LLâ ä
.MM !
CreateBootstrapLoggerMM "
(MM" #
)MM# $
;MM$ %
}NN 
privateTT 
staticTT 
voidTT $
EnsureLogDirectoryExistsTT 0
(TT0 1
stringTT1 7
?TT7 8
logPathTT9 @
)TT@ A
{UU 
ifVV 

(VV 
!VV 
stringVV 
.VV 
IsNullOrEmptyVV !
(VV! "
logPathVV" )
)VV) *
&&VV+ -
!VV. /
	DirectoryVV/ 8
.VV8 9
ExistsVV9 ?
(VV? @
logPathVV@ G
)VVG H
)VVH I
{WW 	
	DirectoryXX 
.XX 
CreateDirectoryXX %
(XX% &
logPathXX& -
)XX- .
;XX. /
}YY 	
}ZZ 
[bb 
SupportedOSPlatformbb 
(bb 
$strbb "
)bb" #
]bb# $
privatecc 
staticcc 
asynccc 
Taskcc 
RunApplicationAsynccc 1
(cc1 2
stringcc2 8
[cc8 9
]cc9 :
argscc; ?
)cc? @
{dd 
Logee 
.ee 
Informationee 
(ee 
$stree -
)ee- .
;ee. /
vargg 
buildergg 
=gg 
WebApplicationgg $
.gg$ %
CreateBuildergg% 2
(gg2 3
argsgg3 7
)gg7 8
;gg8 9$
ValidateJwtConfigurationhh  
(hh  !
builderhh! (
)hh( )
;hh) *
ConfigureSerilogii 
(ii 
builderii  
)ii  !
;ii! "
builderjj 
.jj 
Servicesjj 
.jj 
AddSingletonjj %
<jj% &!
ThresholdOptimizationjj& ;
.jj; <

Middlewarejj< F
.jjF G$
IExceptionResponseMapperjjG _
,jj_ `!
ThresholdOptimizationjja v
.jjv w

Middleware	jjw Å
.
jjÅ Ç%
ExceptionResponseMapper
jjÇ ô
>
jjô ö
(
jjö õ
)
jjõ ú
;
jjú ù
ServiceRegistrationkk 
.kk 
RegisterAllServiceskk /
(kk/ 0
builderkk0 7
)kk7 8
;kk8 9
varmm 
appmm 
=mm 
buildermm 
.mm 
Buildmm 
(mm  
)mm  !
;mm! " 
ConfigureApplicationnn 
(nn 
appnn  
,nn  !
buildernn" )
)nn) *
;nn* +
awaitpp +
InitializeSecurityDatabaseAsyncpp -
(pp- .
apppp. 1
)pp1 2
.pp2 3
ConfigureAwaitpp3 A
(ppA B
falseppB G
)ppG H
;ppH I$
ConfigureSelfTerminationqq  
(qq  !
appqq! $
,qq$ %
builderqq& -
)qq- .
;qq. /
ConfigureRoutesrr 
(rr 
apprr 
)rr 
;rr 
awaittt 
apptt 
.tt 
RunAsynctt 
(tt 
)tt 
;tt 
}uu 
private|| 
static|| 
void|| $
ValidateJwtConfiguration|| 0
(||0 1!
WebApplicationBuilder||1 F
builder||G N
)||N O
{}} 
var~~ 

signingKey~~ 
=~~ 
builder~~  
.~~  !
Configuration~~! .
[~~. /
$str~~/ E
]~~E F
;~~F G
if 

( 
string 
. 
IsNullOrWhiteSpace %
(% &

signingKey& 0
)0 1
)1 2
{
ÄÄ 	
throw
ÅÅ 
new
ÅÅ '
InvalidOperationException
ÅÅ /
(
ÅÅ/ 0
$str
ÇÇ H
+
ÇÇI J
$str
ÉÉ d
+
ÉÉe f
$str
ÑÑ W
)
ÑÑW X
;
ÑÑX Y
}
ÖÖ 	
}
ÜÜ 
private
åå 
static
åå 
void
åå 
ConfigureSerilog
åå (
(
åå( )#
WebApplicationBuilder
åå) >
builder
åå? F
)
ååF G
{
çç 
var
éé 
logPath
éé 
=
éé 
builder
éé 
.
éé 
Configuration
éé +
[
éé+ ,
$str
éé, 9
]
éé9 :
??
éé; =
Path
éé> B
.
ééB C
Combine
ééC J
(
ééJ K

AppContext
ééK U
.
ééU V
BaseDirectory
ééV c
,
ééc d
$str
éée k
)
éék l
;
éél m
var
èè 
logFilePath
èè 
=
èè 
Path
èè 
.
èè 
Combine
èè &
(
èè& '
logPath
èè' .
,
èè. /
$str
èè0 P
)
èèP Q
;
èèQ R&
EnsureLogDirectoryExists
ëë  
(
ëë  !
logPath
ëë! (
)
ëë( )
;
ëë) *
builder
ìì 
.
ìì 
Host
ìì 
.
ìì 

UseSerilog
ìì 
(
ìì  
(
ìì  !
context
ìì! (
,
ìì( )
services
ìì* 2
,
ìì2 3
configuration
ìì4 A
)
ììA B
=>
ììC E
configuration
ììF S
.
îî 
ReadFrom
îî 
.
îî 
Configuration
îî #
(
îî# $
context
îî$ +
.
îî+ ,
Configuration
îî, 9
)
îî9 :
.
ïï 
ReadFrom
ïï 
.
ïï 
Services
ïï 
(
ïï 
services
ïï '
)
ïï' (
.
ññ 
Enrich
ññ 
.
ññ 
FromLogContext
ññ "
(
ññ" #
)
ññ# $
.
óó 
MinimumLevel
óó 
.
óó 
Information
óó %
(
óó% &
)
óó& '
.
òò 
MinimumLevel
òò 
.
òò 
Override
òò "
(
òò" #
$str
òò# 9
,
òò9 :
LogEventLevel
òò; H
.
òòH I
Warning
òòI P
)
òòP Q
.
ôô 
WriteTo
ôô 
.
ôô 
Console
ôô 
(
ôô 
)
ôô 
.
öö 
WriteTo
öö 
.
öö 
File
öö 
(
öö 
path
õõ 
:
õõ 
logFilePath
õõ !
,
õõ! "
rollingInterval
úú 
:
úú  
RollingInterval
úú! 0
.
úú0 1
Day
úú1 4
,
úú4 5$
retainedFileCountLimit
ùù &
:
ùù& '
$num
ùù( *
,
ùù* +
outputTemplate
ûû 
:
ûû 
$strûû  â
)ûûâ ä
)ûûä ã
;ûûã å
}
üü 
private
¶¶ 
static
¶¶ 
void
¶¶ "
ConfigureApplication
¶¶ ,
(
¶¶, -
WebApplication
¶¶- ;
app
¶¶< ?
,
¶¶? @#
WebApplicationBuilder
¶¶A V
builder
¶¶W ^
)
¶¶^ _
{
ßß !
ConfigureMiddleware
©© 
(
©© 
app
©© 
,
©©  
builder
©©! (
)
©©( )
;
©©) *
}
™™ 
private
≥≥ 
static
≥≥ 
void
≥≥ &
ConfigureSelfTermination
≥≥ 0
(
≥≥0 1
WebApplication
≥≥1 ?
app
≥≥@ C
,
≥≥C D#
WebApplicationBuilder
≥≥E Z
builder
≥≥[ b
)
≥≥b c
{
¥¥ 
var
µµ #
enableSelfTermination
µµ !
=
µµ" #
builder
µµ$ +
.
µµ+ ,
Configuration
µµ, 9
.
µµ9 :
GetValue
µµ: B
<
µµB C
bool
µµC G
?
µµG H
>
µµH I
(
µµI J
$str
µµJ a
)
µµa b
??
µµc e
false
µµf k
;
µµk l
if
∑∑ 

(
∑∑ #
enableSelfTermination
∑∑ !
)
∑∑! "
{
∏∏ 	
var
ππ 
terminationState
ππ  
=
ππ! "
new
ππ# &
TerminationState
ππ' 7
{
∫∫ 
ActiveConnections
ªª !
=
ªª" #
$num
ªª$ %
,
ªª% &
ShutdownRequested
ºº !
=
ºº" #
false
ºº$ )
,
ºº) *"
InitialWaitCompleted
ΩΩ $
=
ΩΩ% &
true
ΩΩ' +
}
ææ 
;
ææ )
SelfTerminationConfigurator
øø '
.
øø' (
	Configure
øø( 1
(
øø1 2
app
øø2 5
,
øø5 6
terminationState
øø7 G
,
øøG H#
enableSelfTermination
øøI ^
)
øø^ _
;
øø_ `
}
¿¿ 	
}
¡¡ 
private
…… 
static
…… 
void
…… 
ConfigureRoutes
…… '
(
……' (
WebApplication
……( 6
app
……7 :
)
……: ;
{
   
app
ÀÀ 
.
ÀÀ  
MapControllerRoute
ÀÀ 
(
ÀÀ 
name
ÃÃ 
:
ÃÃ 
$str
ÃÃ 
,
ÃÃ 
pattern
ÕÕ 
:
ÕÕ 
$str
ÕÕ B
)
ÕÕB C
;
ÕÕC D
}
ŒŒ 
private
◊◊ 
static
◊◊ 
void
◊◊ !
ConfigureMiddleware
◊◊ +
(
◊◊+ ,
WebApplication
◊◊, :
app
◊◊; >
,
◊◊> ?#
WebApplicationBuilder
◊◊@ U
builder
◊◊V ]
)
◊◊] ^
{
ÿÿ 1
#GlobalExceptionMiddlewareExtensions
ŸŸ +
.
ŸŸ+ ,'
UseGlobalExceptionHandler
ŸŸ, E
(
ŸŸE F
app
ŸŸF I
)
ŸŸI J
;
ŸŸJ K.
 ConfigureProductionErrorHandling
⁄⁄ (
(
⁄⁄( )
app
⁄⁄) ,
)
⁄⁄, -
;
⁄⁄- .'
ConfigureHttpsRedirection
€€ !
(
€€! "
app
€€" %
,
€€% &
builder
€€' .
)
€€. /
;
€€/ 0)
ConfigureStandardMiddleware
‹‹ #
(
‹‹# $
app
‹‹$ '
)
‹‹' (
;
‹‹( )
}
›› 
private
„„ 
static
„„ 
void
„„ .
 ConfigureProductionErrorHandling
„„ 8
(
„„8 9
WebApplication
„„9 G
app
„„H K
)
„„K L
{
‰‰ 
if
ÂÂ 

(
ÂÂ 
app
ÂÂ 
.
ÂÂ 
Environment
ÂÂ 
.
ÂÂ 
IsDevelopment
ÂÂ )
(
ÂÂ) *
)
ÂÂ* +
)
ÂÂ+ ,
{
ÊÊ 	
return
ÁÁ 
;
ÁÁ 
}
ËË 	
app
ÈÈ 
.
ÈÈ !
UseExceptionHandler
ÈÈ 
(
ÈÈ  
$str
ÈÈ  .
)
ÈÈ. /
;
ÈÈ/ 0
app
ÍÍ 
.
ÍÍ 
UseHsts
ÍÍ 
(
ÍÍ 
)
ÍÍ 
;
ÍÍ 
}
ÎÎ 
private
ÚÚ 
static
ÚÚ 
void
ÚÚ '
ConfigureHttpsRedirection
ÚÚ 1
(
ÚÚ1 2
WebApplication
ÚÚ2 @
app
ÚÚA D
,
ÚÚD E#
WebApplicationBuilder
ÚÚF [
builder
ÚÚ\ c
)
ÚÚc d
{
ÛÛ 
var
ÙÙ !
enableHttpsRedirect
ÙÙ 
=
ÙÙ  !
builder
ÙÙ" )
.
ÙÙ) *
Configuration
ÙÙ* 7
.
ÙÙ7 8
GetValue
ÙÙ8 @
<
ÙÙ@ A
bool
ÙÙA E
?
ÙÙE F
>
ÙÙF G
(
ÙÙG H
$str
ÙÙH ]
)
ÙÙ] ^
??
ÙÙ_ a
false
ÙÙb g
;
ÙÙg h
if
ıı 

(
ıı !
enableHttpsRedirect
ıı 
)
ıı  
{
ˆˆ 	
app
˜˜ 
.
˜˜ !
UseHttpsRedirection
˜˜ #
(
˜˜# $
)
˜˜$ %
;
˜˜% &
}
¯¯ 	
}
˘˘ 
private
ˇˇ 
static
ˇˇ 
void
ˇˇ )
ConfigureStandardMiddleware
ˇˇ 3
(
ˇˇ3 4
WebApplication
ˇˇ4 B
app
ˇˇC F
)
ˇˇF G
{
ÄÄ 
app
ÅÅ 
.
ÅÅ  
UseSecurityHeaders
ÅÅ 
(
ÅÅ 
)
ÅÅ  
;
ÅÅ  !
app
ÇÇ 
.
ÇÇ 
UseStaticFiles
ÇÇ 
(
ÇÇ 
)
ÇÇ 
;
ÇÇ 
app
ÉÉ 
.
ÉÉ 

UseRouting
ÉÉ 
(
ÉÉ 
)
ÉÉ 
;
ÉÉ 
app
ÑÑ 
.
ÑÑ 
UseAuthentication
ÑÑ 
(
ÑÑ 
)
ÑÑ 
;
ÑÑ  
app
ÖÖ 
.
ÖÖ 
UseAuthorization
ÖÖ 
(
ÖÖ 
)
ÖÖ 
;
ÖÖ 
app
ÜÜ 
.
ÜÜ 
UseWebSockets
ÜÜ 
(
ÜÜ 
)
ÜÜ 
;
ÜÜ 
}
áá 
private
ëë 
static
ëë 
async
ëë 
Task
ëë -
InitializeSecurityDatabaseAsync
ëë =
(
ëë= >
WebApplication
ëë> L
app
ëëM P
)
ëëP Q
{
íí 
var
ìì !
rawConnectionString
ìì 
=
ìì  !
app
ìì" %
.
ìì% &
Configuration
ìì& 3
[
ìì3 4
$str
ìì4 Y
]
ììY Z
;
ììZ [
if
îî 

(
îî 
string
îî 
.
îî  
IsNullOrWhiteSpace
îî %
(
îî% &!
rawConnectionString
îî& 9
)
îî9 :
)
îî: ;
{
ïï 	
throw
ññ 
new
ññ '
InvalidOperationException
ññ /
(
ññ/ 0
$stróó Ä
)óóÄ Å
;óóÅ Ç
}
òò 	
using
öö 
var
öö 
scope
öö 
=
öö 
app
öö 
.
öö 
Services
öö &
.
öö& '
CreateScope
öö' 2
(
öö2 3
)
öö3 4
;
öö4 5
var
õõ 
initializer
õõ 
=
õõ 
scope
õõ 
.
õõ  
ServiceProvider
õõ  /
.
õõ/ 0 
GetRequiredService
õõ0 B
<
õõB C!
DatabaseInitializer
õõC V
>
õõV W
(
õõW X
)
õõX Y
;
õõY Z
await
úú 
initializer
úú 
.
úú 
InitializeAsync
úú )
(
úú) *
)
úú* +
.
úú+ ,
ConfigureAwait
úú, :
(
úú: ;
false
úú; @
)
úú@ A
;
úúA B
Log
ùù 
.
ùù 
Information
ùù 
(
ùù 
$str
ùù H
)
ùùH I
;
ùùI J
}
ûû 
}üü 
}†† Ñ
RD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Models\TerminationState.cs
	namespace 	
UI
 
. 
Models 
{ 
public 

class 
TerminationState !
{ 
public 
int 
ActiveConnections $
{% &
get' *
;* +
set, /
;/ 0
}1 2
public 
bool 
ShutdownRequested %
{& '
get( +
;+ ,
set- 0
;0 1
}2 3
public 
bool  
InitialWaitCompleted (
{) *
get+ .
;. /
set0 3
;3 4
}5 6
} 
} ∂
PD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Models\ErrorViewModel.cs
	namespace 	!
ThresholdOptimization
 
.  
Models  &
{ 
public 
class 
ErrorViewModel 
{ 
public 
string	 
? 
	RequestId 
{ 
get  
;  !
set" %
;% &
}' (
public 
bool	 
ShowRequestId 
=> 
!  
string  &
.& '
IsNullOrEmpty' 4
(4 5
	RequestId5 >
)> ?
;? @
} 
}		 Ú/
_D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Middleware\SecurityHeadersMiddleware.cs
	namespace 	!
ThresholdOptimization
 
.  

Middleware  *
{ 
public 

class %
SecurityHeadersMiddleware *
{ 
private 
readonly 
RequestDelegate (
_next) .
;. /
private 
readonly 
IConfiguration '
_configuration( 6
;6 7
public %
SecurityHeadersMiddleware (
(( )
RequestDelegate) 8
next9 =
,= >
IConfiguration? M
configurationN [
)[ \
{ 	!
ArgumentNullException !
.! "
ThrowIfNull" -
(- .
next. 2
)2 3
;3 4!
ArgumentNullException !
.! "
ThrowIfNull" -
(- .
configuration. ;
); <
;< =
_next 
= 
next 
; 
_configuration 
= 
configuration *
;* +
} 	
public$$ 
async$$ 
Task$$ 
InvokeAsync$$ %
($$% &
HttpContext$$& 1
context$$2 9
)$$9 :
{%% 	
var&& 
isDevelopment&& 
=&& 
context&&  '
.&&' (
RequestServices&&( 7
.&&7 8
GetRequiredService&&8 J
<&&J K
IWebHostEnvironment&&K ^
>&&^ _
(&&_ `
)&&` a
.&&a b
IsDevelopment&&b o
(&&o p
)&&p q
;&&q r
context)) 
.)) 
Response)) 
.)) 
Headers)) $
[))$ %
HeaderNames))% 0
.))0 1
XContentTypeOptions))1 D
]))D E
=))F G
$str))H Q
;))Q R
context-- 
.-- 
Response-- 
.-- 
Headers-- $
[--$ %
HeaderNames--% 0
.--0 1
XFrameOptions--1 >
]--> ?
=--@ A
$str--B N
;--N O
context.. 
... 
Response.. 
... 
Headers.. $
[..$ %
HeaderNames..% 0
...0 1
XXSSProtection..1 ?
]..? @
=..A B
$str..C R
;..R S
context// 
.// 
Response// 
.// 
Headers// $
[//$ %
$str//% 6
]//6 7
=//8 9
$str//: [
;//[ \
var22 
dataExplorerUrl22 
=22  !
_configuration22" 0
.220 1
GetValue221 9
<229 :
string22: @
>22@ A
(22A B
$str22B S
)22S T
??22U W
string22X ^
.22^ _
Empty22_ d
;22d e
var33 
allowedFrameSources33 #
=33$ %
new33& )
List33* .
<33. /
string33/ 5
>335 6
{337 8
$str339 A
}33B C
;33C D
if66 
(66 
!66 
string66 
.66 
IsNullOrWhiteSpace66 *
(66* +
dataExplorerUrl66+ :
)66: ;
)66; <
{77 
try88 
{99 
var:: 
uri:: 
=:: 
new:: !
Uri::" %
(::% &
dataExplorerUrl::& 5
)::5 6
;::6 7
var;; 
origin;; 
=;;  
$";;! #
{;;# $
uri;;$ '
.;;' (
Scheme;;( .
};;. /
$str;;/ 2
{;;2 3
uri;;3 6
.;;6 7
	Authority;;7 @
};;@ A
";;A B
;;;B C
if<< 
(<< 
!<< 
allowedFrameSources<< ,
.<<, -
Contains<<- 5
(<<5 6
origin<<6 <
)<<< =
)<<= >
{== 
allowedFrameSources>> +
.>>+ ,
Add>>, /
(>>/ 0
origin>>0 6
)>>6 7
;>>7 8
}?? 
}@@ 
catchAA 
{BB 
}DD 
}EE 
varHH 
cspHH 
=HH 
$strHH ,
+HH- .
$strII C
+IID E
$strJJ 4
+JJ5 6
$strKK /
+KK0 1
$strLL )
+LL* +
$"MM 
$strMM 
{MM 
stringMM #
.MM# $
JoinMM$ (
(MM( )
$strMM) ,
,MM, -
allowedFrameSourcesMM. A
)MMA B
}MMB C
$strMMC E
"MME F
+MMG H
$strNN )
;NN) *
ifQQ 
(QQ 
isDevelopmentQQ 
)QQ 
{RR 
cspSS 
+=SS 
$strSS w
;SSw x
}TT 
elseUU 
{VV 
cspWW 
+=WW 
$strWW -
;WW- .
}XX 
contextZZ 
.ZZ 
ResponseZZ 
.ZZ 
HeadersZZ $
[ZZ$ %
HeaderNamesZZ% 0
.ZZ0 1!
ContentSecurityPolicyZZ1 F
]ZZF G
=ZZH I
cspZZJ M
;ZZM N
await\\ 
_next\\ 
(\\ 
context\\ 
)\\  
;\\  !
}]] 	
}^^ 
publiccc 

staticcc 
classcc /
#SecurityHeadersMiddlewareExtensionscc ;
{dd 
publicjj 
staticjj 
IApplicationBuilderjj )
UseSecurityHeadersjj* <
(jj< =
thisjj= A
IApplicationBuilderjjB U
appjjV Y
)jjY Z
{kk 	!
ArgumentNullExceptionll !
.ll! "
ThrowIfNullll" -
(ll- .
appll. 1
)ll1 2
;ll2 3
returnnn 
appnn 
.nn 
UseMiddlewarenn $
<nn$ %%
SecurityHeadersMiddlewarenn% >
>nn> ?
(nn? @
)nn@ A
;nnA B
}oo 	
}pp 
}qq Ï+
_D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Middleware\GlobalExceptionMiddleware.cs
	namespace 	!
ThresholdOptimization
 
.  

Middleware  *
{ 
public 

sealed 
class %
GlobalExceptionMiddleware 1
{		 
private

 
readonly

 
RequestDelegate

 (
_next

) .
;

. /
private 
readonly 
ILogger  
<  !%
GlobalExceptionMiddleware! :
>: ;
_logger< C
;C D
private 
readonly 
IWebHostEnvironment ,
_environment- 9
;9 :
private 
readonly $
IExceptionResponseMapper 1$
_exceptionResponseMapper2 J
;J K
public %
GlobalExceptionMiddleware (
(( )
RequestDelegate 
next  
,  !
ILogger 
< %
GlobalExceptionMiddleware -
>- .
logger/ 5
,5 6
IWebHostEnvironment 
environment  +
,+ ,$
IExceptionResponseMapper $#
exceptionResponseMapper% <
)< =
{ 	
_next 
= 
next 
?? 
throw !
new" %!
ArgumentNullException& ;
(; <
nameof< B
(B C
nextC G
)G H
)H I
;I J
_logger 
= 
logger 
?? 
throw  %
new& )!
ArgumentNullException* ?
(? @
nameof@ F
(F G
loggerG M
)M N
)N O
;O P
_environment 
= 
environment &
??' )
throw* /
new0 3!
ArgumentNullException4 I
(I J
nameofJ P
(P Q
environmentQ \
)\ ]
)] ^
;^ _$
_exceptionResponseMapper $
=% &#
exceptionResponseMapper' >
??? A
throwB G
newH K!
ArgumentNullExceptionL a
(a b
nameofb h
(h i$
exceptionResponseMapper	i Ä
)
Ä Å
)
Å Ç
;
Ç É
} 	
public&& 
async&& 
Task&& 
InvokeAsync&& %
(&&% &
HttpContext&&& 1
context&&2 9
)&&9 :
{'' 	
try(( 
{)) 
await** 
_next** 
(** 
context** #
)**# $
;**$ %
}++ 
catch,, 
(,, 
	Exception,, 
ex,, 
),,  
{-- 
var.. 
traceId.. 
=.. 
context.. %
...% &
TraceIdentifier..& 5
;..5 6
var// 
mapped// 
=// $
_exceptionResponseMapper// 5
.//5 6
Map//6 9
(//9 :
ex//: <
,//< =
traceId//> E
,//E F
_environment//G S
.//S T
IsDevelopment//T a
(//a b
)//b c
)//c d
;//d e
if11 
(11 
mapped11 
.11 
ShouldLogAsError11 +
)11+ ,
{22 
_logger33 
.33 
LogError33 $
(33$ %
ex33% '
,33' (
$str33) R
,33R S
traceId33T [
)33[ \
;33\ ]
}44 
else55 
{66 
_logger77 
.77 

LogWarning77 &
(77& '
ex77' )
,77) *
$str77+ ^
,77^ _
traceId77` g
)77g h
;77h i
}88 
if:: 
(:: 
context:: 
.:: 
Response:: $
.::$ %

HasStarted::% /
)::/ 0
{;; 
throw<< 
;<< 
}== 
context?? 
.?? 
Response??  
.??  !
Clear??! &
(??& '
)??' (
;??( )
context@@ 
.@@ 
Response@@  
.@@  !

StatusCode@@! +
=@@, -
mapped@@. 4
.@@4 5

StatusCode@@5 ?
;@@? @
contextAA 
.AA 
ResponseAA  
.AA  !
ContentTypeAA! ,
=AA- .
$strAA/ A
;AAA B
awaitBB 
contextBB 
.BB 
ResponseBB &
.BB& '

WriteAsyncBB' 1
(BB1 2
JsonSerializerBB2 @
.BB@ A
	SerializeBBA J
(BBJ K
mappedBBK Q
.BBQ R
ResponseBBR Z
)BBZ [
)BB[ \
;BB\ ]
}CC 
}DD 	
}EE 
publicJJ 

staticJJ 
classJJ /
#GlobalExceptionMiddlewareExtensionsJJ ;
{KK 
publicQQ 
staticQQ 
IApplicationBuilderQQ )%
UseGlobalExceptionHandlerQQ* C
(QQC D
thisQQD H
IApplicationBuilderQQI \
appQQ] `
)QQ` a
{RR 	!
ArgumentNullExceptionSS !
.SS! "
ThrowIfNullSS" -
(SS- .
appSS. 1
)SS1 2
;SS2 3
returnTT 
appTT 
.TT 
UseMiddlewareTT $
<TT$ %%
GlobalExceptionMiddlewareTT% >
>TT> ?
(TT? @
)TT@ A
;TTA B
}UU 	
}VV 
}WW ¬
]D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Middleware\ExceptionResponseMapper.cs
	namespace 	!
ThresholdOptimization
 
.  

Middleware  *
{ 
public		 

	interface		 $
IExceptionResponseMapper		 -
{

 #
MappedExceptionResponse 
Map  #
(# $
	Exception$ -
	exception. 7
,7 8
string9 ?
traceId@ G
,G H
boolI M
isDevelopmentN [
)[ \
;\ ]
} 
public 

sealed 
class #
ExceptionResponseMapper /
:0 1$
IExceptionResponseMapper2 J
{ 
public #
MappedExceptionResponse &
Map' *
(* +
	Exception+ 4
	exception5 >
,> ?
string@ F
traceIdG N
,N O
boolP T
isDevelopmentU b
)b c
{ 	
if 
( 
	exception 
is 
AppException )
appException* 6
)6 7
{ 
return 
new #
MappedExceptionResponse 2
(2 3
(   
int   
)   
appException   %
.  % &

StatusCode  & 0
,  0 1
new!! 
ErrorResponse!! %
(!!% &
success"" 
:""  
false""! &
,""& '
message## 
:##  
appException##! -
.##- .
Message##. 5
,##5 6
traceId$$ 
:$$  
traceId$$! (
,$$( )
	errorCode%% !
:%%! "
appException%%# /
.%%/ 0
	ErrorCode%%0 9
,%%9 :
detail&& 
:&& 
isDevelopment&&  -
?&&. /
	exception&&0 9
.&&9 :
InnerException&&: H
?&&H I
.&&I J
Message&&J Q
:&&R S
null&&T X
)&&X Y
,&&Y Z
ShouldLogAsError'' $
:''$ %
appException''& 2
.''2 3

StatusCode''3 =
>=''> @
HttpStatusCode''A O
.''O P
InternalServerError''P c
)''c d
;''d e
}(( 
return** 
new** #
MappedExceptionResponse** .
(**. /
StatusCodes++ 
.++ (
Status500InternalServerError++ 8
,++8 9
new,, 
ErrorResponse,, !
(,,! "
success-- 
:-- 
false-- "
,--" #
message.. 
:.. 
$str.. <
,..< =
traceId// 
:// 
traceId// $
,//$ %
	errorCode00 
:00 
$str00 4
,004 5
detail11 
:11 
isDevelopment11 )
?11* +
	exception11, 5
.115 6
Message116 =
:11> ?
null11@ D
)11D E
,11E F
ShouldLogAsError22  
:22  !
true22" &
)22& '
;22' (
}33 	
}44 
public>> 

sealed>> 
record>> 
ErrorResponse>> &
(>>& '
bool?? 
success?? 
,?? 
string@@ 
message@@ 
,@@ 
stringAA 
traceIdAA 
,AA 
stringBB 
	errorCodeBB 
,BB 
stringCC 
?CC 
detailCC 
)CC 
;CC 
publicKK 

sealedKK 
recordKK #
MappedExceptionResponseKK 0
(KK0 1
intLL 

StatusCodeLL 
,LL 
ErrorResponseMM 
ResponseMM 
,MM 
boolNN 
ShouldLogAsErrorNN 
)NN 
;NN 
}OO ñ	
XD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Helpers\ConnectionStringRegex.cs
	namespace 	!
ThresholdOptimization
 
.  
Helpers  '
;' (
internal 
static	 
partial 
class !
ConnectionStringRegex 3
{		 
[ 
GeneratedRegex 
( 
$str -
,- .
RegexOptions/ ;
.; <

IgnoreCase< F
|G H
RegexOptionsI U
.U V
CompiledV ^
)^ _
]_ `
public 

static 
partial 
Regex 
PasswordExtract  /
(/ 0
)0 1
;1 2
[ 
GeneratedRegex 
( 
$str +
,+ ,
RegexOptions- 9
.9 :

IgnoreCase: D
|E F
RegexOptionsG S
.S T
CompiledT \
)\ ]
]] ^
public 

static 
partial 
Regex 
PasswordReplace  /
(/ 0
)0 1
;1 2
} –t
YD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Helpers\ConnectionStringHelper.cs
	namespace 	!
ThresholdOptimization
 
.  
Helpers  '
;' (
[ 
SupportedOSPlatform 
( 
$str 
) 
]  
public 
static 
class "
ConnectionStringHelper *
{ 
[++ 
SupportedOSPlatform++ 
(++ 
$str++ "
)++" #
]++# $
public,, 

static,, 
string,, #
DecryptConnectionString,, 0
(,,0 1
string,,1 7
connectionString,,8 H
),,H I
{-- 
if.. 

(.. 
string.. 
... 
IsNullOrWhiteSpace.. %
(..% &
connectionString..& 6
)..6 7
)..7 8
{// 	
return00 
connectionString00 #
??00$ &
string00' -
.00- .
Empty00. 3
;003 4
}11 	
if33 

(33 "
UsesIntegratedSecurity33 "
(33" #
connectionString33# 3
)333 4
)334 5
{44 	
return55 
connectionString55 #
;55# $
}66 	
var88 
encryptedPassword88 
=88 /
#ExtractPasswordFromConnectionString88  C
(88C D
connectionString88D T
)88T U
;88U V
if99 

(99 
string99 
.99 
IsNullOrWhiteSpace99 %
(99% &
encryptedPassword99& 7
)997 8
)998 9
{:: 	
return;; 
connectionString;; #
;;;# $
}<< 	
var>> 
decryptedPassword>> 
=>> 
DecryptPassword>>  /
(>>/ 0
encryptedPassword>>0 A
)>>A B
;>>B C
if?? 

(?? 
decryptedPassword?? 
==??  
null??! %
)??% &
{@@ 	
returnAA 
connectionStringAA #
;AA# $
}BB 	
returnDD #
RebuildConnectionStringDD &
(DD& '
connectionStringDD' 7
,DD7 8
decryptedPasswordDD9 J
)DDJ K
;DDK L
}EE 
privateJJ 
staticJJ 
boolJJ "
UsesIntegratedSecurityJJ .
(JJ. /
stringJJ/ 5
connectionStringJJ6 F
)JJF G
{KK 
returnLL 
connectionStringLL 
.LL  
ContainsLL  (
(LL( )
$strLL) C
,LLC D
StringComparisonLLE U
.LLU V
OrdinalIgnoreCaseLLV g
)LLg h
||LLi k
connectionStringMM 
.MM  
ContainsMM  (
(MM( )
$strMM) C
,MMC D
StringComparisonMME U
.MMU V
OrdinalIgnoreCaseMMV g
)MMg h
;MMh i
}NN 
privatePP 
staticPP 
stringPP 
?PP /
#ExtractPasswordFromConnectionStringPP >
(PP> ?
stringPP? E
connectionStringPPF V
)PPV W
{QQ 
varRR 
passwordMatchRR 
=RR !
ConnectionStringRegexRR 1
.RR1 2
PasswordExtractRR2 A
(RRA B
)RRB C
.RRC D
MatchRRD I
(RRI J
connectionStringRRJ Z
)RRZ [
;RR[ \
ifTT 

(TT 
!TT  
IsValidPasswordMatchTT !
(TT! "
passwordMatchTT" /
)TT/ 0
)TT0 1
{UU 	
LogVV 
.VV 
WarningVV 
(VV 
$strVV @
)VV@ A
;VVA B
returnWW 
nullWW 
;WW 
}XX 	
varZZ 
encryptedPasswordZZ 
=ZZ 
passwordMatchZZ  -
.ZZ- .
GroupsZZ. 4
[ZZ4 5
$numZZ5 6
]ZZ6 7
.ZZ7 8
ValueZZ8 =
.ZZ= >
TrimZZ> B
(ZZB C
)ZZC D
;ZZD E
if\\ 

(\\ 
string\\ 
.\\ 
IsNullOrWhiteSpace\\ %
(\\% &
encryptedPassword\\& 7
)\\7 8
)\\8 9
{]] 	
Log^^ 
.^^ 
Warning^^ 
(^^ 
$str^^ F
)^^F G
;^^G H
return__ 
null__ 
;__ 
}`` 	
Logbb 
.bb 
Informationbb 
(bb 
$strbb _
,bb_ `
encryptedPasswordbba r
.bbr s
Lengthbbs y
)bby z
;bbz {
returncc 
encryptedPasswordcc  
;cc  !
}dd 
privateii 
staticii 
boolii  
IsValidPasswordMatchii ,
(ii, -
Systemii- 3
.ii3 4
Textii4 8
.ii8 9
RegularExpressionsii9 K
.iiK L
MatchiiL Q
passwordMatchiiR _
)ii_ `
{jj 
returnkk 
passwordMatchkk 
.kk 
Successkk $
&&kk% '
passwordMatchkk( 5
.kk5 6
Groupskk6 <
.kk< =
Countkk= B
>=kkC E
$numkkF G
;kkG H
}ll 
[nn 
SupportedOSPlatformnn 
(nn 
$strnn "
)nn" #
]nn# $
privateoo 
staticoo 
stringoo 
?oo 
DecryptPasswordoo *
(oo* +
stringoo+ 1
encryptedPasswordoo2 C
)ooC D
{pp 
ifqq 

(qq 
!qq 
OperatingSystemqq 
.qq 
	IsWindowsqq &
(qq& '
)qq' (
)qq( )
{rr 	
Logss 
.ss 
Warningss 
(ss 
$strss [
)ss[ \
;ss\ ]
returntt 
nulltt 
;tt 
}uu 	
tryww 
{xx 	 
LogDecryptionAttemptyy  
(yy  !
encryptedPasswordyy! 2
)yy2 3
;yy3 4
varzz 
decryptedPasswordzz !
=zz" ##
SecureCredentialManagerzz$ ;
.zz; <
GetCredentialzz< I
(zzI J
encryptedPasswordzzJ [
,zz[ \
loggerzz] c
:zzc d
nullzze i
)zzi j
;zzj k 
LogDecryptionSuccess{{  
({{  !
decryptedPassword{{! 2
){{2 3
;{{3 4
return|| 
decryptedPassword|| $
;||$ %
}}} 	
catch~~ 
(~~ 
	Exception~~ 
ex~~ 
)~~ 
{ 	 
LogDecryptionError
ÄÄ 
(
ÄÄ 
ex
ÄÄ !
)
ÄÄ! "
;
ÄÄ" #
return
ÅÅ 
null
ÅÅ 
;
ÅÅ 
}
ÇÇ 	
}
ÉÉ 
private
àà 
static
àà 
void
àà "
LogDecryptionAttempt
àà ,
(
àà, -
string
àà- 3
encryptedPassword
àà4 E
)
ààE F
{
ââ 
Log
ää 
.
ää 
Information
ää 
(
ää 
$str
ää ]
,
ää] ^
encryptedPassword
ää_ p
.
ääp q
Length
ääq w
)
ääw x
;
ääx y
var
ãã 
preview
ãã 
=
ãã 
encryptedPassword
ãã '
.
ãã' (
Length
ãã( .
>
ãã/ 0
$num
ãã1 3
?
ãã4 5
string
ãã6 <
.
ãã< =
Concat
ãã= C
(
ããC D
encryptedPassword
ããD U
.
ããU V
AsSpan
ããV \
(
ãã\ ]
$num
ãã] ^
,
ãã^ _
$num
ãã` b
)
ããb c
,
ããc d
$str
ããe j
)
ããj k
:
ããl m
encryptedPassword
ããn 
;ãã Ä
Log
åå 
.
åå 
Debug
åå 
(
åå 
$str
åå C
,
ååC D
preview
ååE L
)
ååL M
;
ååM N
}
çç 
private
èè 
static
èè 
void
èè "
LogDecryptionSuccess
èè ,
(
èè, -
string
èè- 3
decryptedPassword
èè4 E
)
èèE F
{
êê 
Log
ëë 
.
ëë 
Information
ëë 
(
ëë 
$str
ëë ^
,
ëë^ _
decryptedPassword
ëë` q
.
ëëq r
Length
ëër x
)
ëëx y
;
ëëy z
}
íí 
private
óó 
static
óó 
void
óó  
LogDecryptionError
óó *
(
óó* +
	Exception
óó+ 4
ex
óó5 7
)
óó7 8
{
òò 
Log
ôô 
.
ôô 
Error
ôô 
(
ôô 
ex
ôô 
,
ôô 
$str
ôô {
,
ôô{ |
ex
ôô} 
.ôô Ä
MessageôôÄ á
)ôôá à
;ôôà â
if
öö 

(
öö 
ex
öö 
.
öö 
InnerException
öö 
!=
öö  
null
öö! %
)
öö% &
{
õõ 	
Log
úú 
.
úú 
Error
úú 
(
úú 
ex
úú 
.
úú 
InnerException
úú '
,
úú' (
$str
úú) E
,
úúE F
ex
úúG I
.
úúI J
InnerException
úúJ X
.
úúX Y
Message
úúY `
)
úú` a
;
úúa b
}
ùù 	
}
ûû 
private
££ 
static
££ 
string
££ %
RebuildConnectionString
££ 1
(
££1 2
string
££2 8
connectionString
££9 I
,
££I J
string
££K Q
decryptedPassword
££R c
)
££c d
{
§§ 
try
•• 
{
¶¶ 	
return
ßß 3
%RebuildWithSqlConnectionStringBuilder
ßß 8
(
ßß8 9
connectionString
ßß9 I
,
ßßI J
decryptedPassword
ßßK \
)
ßß\ ]
;
ßß] ^
}
®® 	
catch
©© 
(
©© 
	Exception
©© 
ex
©© 
)
©© 
{
™™ 	
Log
´´ 
.
´´ 
Warning
´´ 
(
´´ 
ex
´´ 
,
´´ 
$str´´ ç
,´´ç é
ex´´è ë
.´´ë í
Message´´í ô
)´´ô ö
;´´ö õ
return
¨¨ #
ConnectionStringRegex
¨¨ (
.
¨¨( )
PasswordReplace
¨¨) 8
(
¨¨8 9
)
¨¨9 :
.
¨¨: ;
Replace
¨¨; B
(
¨¨B C
connectionString
¨¨C S
,
¨¨S T
$"
¨¨U W
$str
¨¨W `
{
¨¨` a
decryptedPassword
¨¨a r
}
¨¨r s
"
¨¨s t
)
¨¨t u
;
¨¨u v
}
≠≠ 	
}
ÆÆ 
private
∞∞ 
static
∞∞ 
string
∞∞ 3
%RebuildWithSqlConnectionStringBuilder
∞∞ ?
(
∞∞? @
string
∞∞@ F
connectionString
∞∞G W
,
∞∞W X
string
∞∞Y _
decryptedPassword
∞∞` q
)
∞∞q r
{
±± 
var
≤≤ 
builder
≤≤ 
=
≤≤ 
new
≤≤ (
SqlConnectionStringBuilder
≤≤ 4
(
≤≤4 5
connectionString
≤≤5 E
)
≤≤E F
;
≤≤F G
builder
≥≥ 
.
≥≥ 
Password
≥≥ 
=
≥≥ 
decryptedPassword
≥≥ ,
;
≥≥, -
var
µµ #
finalConnectionString
µµ !
=
µµ" #
builder
µµ$ +
.
µµ+ ,
ConnectionString
µµ, <
;
µµ< =
Log
∂∂ 
.
∂∂ 
Information
∂∂ 
(
∂∂ 
$str∂∂ Ö
,∂∂Ö Ü%
finalConnectionString∂∂á ú
.∂∂ú ù
Length∂∂ù £
)∂∂£ §
;∂∂§ •.
 VerifyPasswordInConnectionString
∏∏ (
(
∏∏( )#
finalConnectionString
∏∏) >
,
∏∏> ?
decryptedPassword
∏∏@ Q
)
∏∏Q R
;
∏∏R S
return
ππ #
finalConnectionString
ππ $
;
ππ$ %
}
∫∫ 
private
øø 
static
øø 
void
øø .
 VerifyPasswordInConnectionString
øø 8
(
øø8 9
string
øø9 ?
connectionString
øø@ P
,
øøP Q
string
øøR X
decryptedPassword
øøY j
)
øøj k
{
¿¿ 
var
¡¡ 
verifyBuilder
¡¡ 
=
¡¡ 
new
¡¡ (
SqlConnectionStringBuilder
¡¡  :
(
¡¡: ;
connectionString
¡¡; K
)
¡¡K L
;
¡¡L M
if
¬¬ 

(
¬¬ 
verifyBuilder
¬¬ 
.
¬¬ 
Password
¬¬ "
==
¬¬# %
decryptedPassword
¬¬& 7
)
¬¬7 8
{
√√ 	,
LogPasswordVerificationSuccess
ƒƒ *
(
ƒƒ* +
decryptedPassword
ƒƒ+ <
,
ƒƒ< =
verifyBuilder
ƒƒ> K
)
ƒƒK L
;
ƒƒL M
}
≈≈ 	
else
∆∆ 
{
«« 	!
LogPasswordMismatch
»» 
(
»»  
decryptedPassword
»»  1
,
»»1 2
verifyBuilder
»»3 @
)
»»@ A
;
»»A B
}
…… 	
}
   
private
ÃÃ 
static
ÃÃ 
void
ÃÃ ,
LogPasswordVerificationSuccess
ÃÃ 6
(
ÃÃ6 7
string
ÃÃ7 =
decryptedPassword
ÃÃ> O
,
ÃÃO P(
SqlConnectionStringBuilder
ÃÃQ k
builder
ÃÃl s
)
ÃÃs t
{
ÕÕ 
Log
ŒŒ 
.
ŒŒ 
Information
ŒŒ 
(
ŒŒ 
$str
ŒŒ m
,
ŒŒm n 
decryptedPasswordŒŒo Ä
.ŒŒÄ Å
LengthŒŒÅ á
)ŒŒá à
;ŒŒà â
Log
œœ 
.
œœ 
Information
œœ 
(
œœ 
$str
œœ c
,
œœc d
builder
–– 
.
–– 

DataSource
–– 
,
–– 
builder
––  '
.
––' (
InitialCatalog
––( 6
,
––6 7
builder
––8 ?
.
––? @
UserID
––@ F
)
––F G
;
––G H
}
—— 
private
÷÷ 
static
÷÷ 
void
÷÷ !
LogPasswordMismatch
÷÷ +
(
÷÷+ ,
string
÷÷, 2
decryptedPassword
÷÷3 D
,
÷÷D E(
SqlConnectionStringBuilder
÷÷F `
builder
÷÷a h
)
÷÷h i
{
◊◊ 
Log
ÿÿ 
.
ÿÿ 
Warning
ÿÿ 
(
ÿÿ 
$strÿÿ É
,ÿÿÉ Ñ
decryptedPassword
ŸŸ 
.
ŸŸ 
Length
ŸŸ $
,
ŸŸ$ %
builder
ŸŸ& -
.
ŸŸ- .
Password
ŸŸ. 6
?
ŸŸ6 7
.
ŸŸ7 8
Length
ŸŸ8 >
??
ŸŸ? A
$num
ŸŸB C
)
ŸŸC D
;
ŸŸD E
}
⁄⁄ 
}€€ âI
aD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Extensions\SelfTerminationConfigurator.cs
	namespace 	
UI
 
. 

Extensions 
{ 
public 

static 
class '
SelfTerminationConfigurator 3
{		 
public

 
static

 
void

 
	Configure

 $
(

$ %
WebApplication

% 3
app

4 7
,

7 8
TerminationState

9 I
state

J O
,

O P
bool

Q U!
enableSelfTermination

V k
)

k l
{ 	
MapConnectEndpoint 
( 
app "
," #
state$ )
)) *
;* +
MapScriptEndpoint 
( 
app !
)! "
;" #!
MapDisconnectEndpoint !
(! "
app" %
,% &
state' ,
,, -!
enableSelfTermination. C
)C D
;D E 
MapWebSocketEndpoint  
(  !
app! $
)$ %
;% &
} 	
private 
static 
void 
MapConnectEndpoint .
(. /
WebApplication/ =
app> A
,A B
TerminationStateC S
stateT Y
)Y Z
{ 	
app 
. 
MapGet 
( 
$str !
,! "
async# (
context) 0
=>1 3
{ 
var 
connections 
=  !
state" '
.' (
ActiveConnections( 9
;9 :
Interlocked 
. 
	Increment %
(% &
ref& )
connections* 5
)5 6
;6 7
state 
. 
ActiveConnections '
=( )
connections* 5
;5 6
Log 
. 
Information 
(  
$str  [
,[ \
connections] h
)h i
;i j
await 
context 
. 
Response &
.& '

WriteAsync' 1
(1 2
$str2 =
)= >
;> ?
} 
) 
; 
} 	
private 
static 
void 
MapScriptEndpoint -
(- .
WebApplication. <
app= @
)@ A
{ 	
app   
.   
MapGet   
(   
$str   #
,  # $
async  % *
context  + 2
=>  3 5
{!! 
var"" 
script"" 
="" 
$str"* 
;** 
context++ 
.++ 
Response++  
.++  !
ContentType++! ,
=++- .
$str++/ G
;++G H
await,, 
context,, 
.,, 
Response,, &
.,,& '

WriteAsync,,' 1
(,,1 2
script,,2 8
),,8 9
;,,9 :
}-- 
)-- 
;-- 
}.. 	
private00 
static00 
void00 !
MapDisconnectEndpoint00 1
(001 2
WebApplication002 @
app00A D
,00D E
TerminationState00F V
state00W \
,00\ ]
bool00^ b!
enableSelfTermination00c x
)00x y
{11 	
app22 
.22 
MapPost22 
(22 
$str22 %
,22% &
async22' ,
context22- 4
=>225 7
{33 
var44 
connections44 
=44  !
state44" '
.44' (
ActiveConnections44( 9
;449 :
if55 
(55 
Interlocked55 
.55  
	Decrement55  )
(55) *
ref55* -
connections55. 9
)559 :
==55; =
$num55> ?
&&55@ B
state55C H
.55H I 
InitialWaitCompleted55I ]
)55] ^
{66 
state77 
.77 
ActiveConnections77 +
=77, -
connections77. 9
;779 :
await88 
Task88 
.88 
Delay88 $
(88$ %
$num88% )
)88) *
;88* +
TryShutdown99 
(99  
state99  %
,99% &!
enableSelfTermination99' <
)99< =
;99= >
}:: 
else;; 
{<< 
state== 
.== 
ActiveConnections== +
===, -
connections==. 9
;==9 :
}>> 
Log?? 
.?? 
Information?? 
(??  
$str??  ^
,??^ _
connections??` k
)??k l
;??l m
await@@ 
context@@ 
.@@ 
Response@@ &
.@@& '

WriteAsync@@' 1
(@@1 2
$str@@2 @
)@@@ A
;@@A B
}AA 
)AA 
;AA 
}BB 	
privateDD 
staticDD 
voidDD 
TryShutdownDD '
(DD' (
TerminationStateDD( 8
stateDD9 >
,DD> ?
boolDD@ D!
enableSelfTerminationDDE Z
)DDZ [
{EE 	
ifFF 
(FF 
stateFF 
.FF 
ActiveConnectionsFF '
!=FF( *
$numFF+ ,
||FF- /
stateFF0 5
.FF5 6
ShutdownRequestedFF6 G
||FFH J
!FFK L!
enableSelfTerminationFFL a
)FFa b
{GG 
returnHH 
;HH 
}II 
stateJJ 
.JJ 
ShutdownRequestedJJ #
=JJ$ %
trueJJ& *
;JJ* +
LogKK 
.KK 
WarningKK 
(KK 
$strKK A
)KKA B
;KKB C!
StopAllInstancesOfExeLL !
(LL! "
$strLL" *
)LL* +
;LL+ ,
LogMM 
.MM 
CloseAndFlushMM 
(MM 
)MM 
;MM  
EnvironmentNN 
.NN 
ExitNN 
(NN 
$numNN 
)NN 
;NN  
}OO 	
privateQQ 
staticQQ 
voidQQ  
MapWebSocketEndpointQQ 0
(QQ0 1
WebApplicationQQ1 ?
appQQ@ C
)QQC D
{RR 	
appSS 
.SS 
MapGetSS 
(SS 
$strSS 
,SS 
asyncSS #
contextSS$ +
=>SS, .
{TT 
ifUU 
(UU 
!UU 
contextUU 
.UU 

WebSocketsUU '
.UU' (
IsWebSocketRequestUU( :
)UU: ;
{VV 
returnWW 
;WW 
}XX 
LogYY 
.YY 
DebugYY 
(YY 
$strYY 9
)YY9 :
;YY: ;
usingZZ 
varZZ 
	webSocketZZ #
=ZZ$ %
awaitZZ& +
contextZZ, 3
.ZZ3 4

WebSocketsZZ4 >
.ZZ> ? 
AcceptWebSocketAsyncZZ? S
(ZZS T
)ZZT U
;ZZU V
while[[ 
([[ 
	webSocket[[  
.[[  !
State[[! &
==[[' )
WebSocketState[[* 8
.[[8 9
Open[[9 =
)[[= >
{\\ 
await]] 
Task]] 
.]] 
Delay]] $
(]]$ %
$num]]% )
)]]) *
;]]* +
}^^ 
Log__ 
.__ 
Debug__ 
(__ 
$str__ 7
)__7 8
;__8 9
}`` 
)`` 
;`` 
}aa 	
privatecc 
staticcc 
voidcc !
StopAllInstancesOfExecc 1
(cc1 2
stringcc2 8
exeNamecc9 @
)cc@ A
{dd 	
tryee 
{ff 
vargg 
	processesgg 
=gg 
Processgg  '
.gg' (
GetProcessesByNamegg( :
(gg: ;
exeNamegg; B
)ggB C
;ggC D
ifhh 
(hh 
	processeshh 
.hh 
Lengthhh $
==hh% '
$numhh( )
)hh) *
{ii 
Logjj 
.jj 
Informationjj #
(jj# $
$strjj$ M
,jjM N
exeNamejjO V
)jjV W
;jjW X
returnkk 
;kk 
}ll 
foreachnn 
(nn 
varnn 
processnn $
innn% '
	processesnn( 1
)nn1 2
{oo 
processpp 
.pp 
Killpp  
(pp  !
)pp! "
;pp" #
processqq 
.qq 
WaitForExitqq '
(qq' (
)qq( )
;qq) *
}rr 
Logss 
.ss 
Informationss 
(ss  
$strss  N
,ssN O
exeNamessP W
)ssW X
;ssX Y
}tt 
catchuu 
(uu 
	Exceptionuu 
exuu 
)uu  
{vv 
Logww 
.ww 
Errorww 
(ww 
exww 
,ww 
$strww 8
,ww8 9
exeNameww: A
)wwA B
;wwB C
}xx 
}yy 	
}zz 
}{{ â

RD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Exceptions\AppException.cs
	namespace 	!
ThresholdOptimization
 
.  

Exceptions  *
{ 
public 

abstract 
class 
AppException &
:' (
	Exception) 2
{		 
	protected 
AppException 
( 
string %
message& -
,- .
HttpStatusCode/ =

statusCode> H
,H I
stringJ P
	errorCodeQ Z
,Z [
	Exception\ e
?e f
innerExceptiong u
=v w
nullx |
)| }
: 
base 
( 
message 
, 
innerException *
)* +
{ 	

StatusCode 
= 

statusCode #
;# $
	ErrorCode 
= 
	errorCode !
;! "
} 	
public 
HttpStatusCode 

StatusCode (
{) *
get+ .
;. /
}0 1
public   
string   
	ErrorCode   
{    !
get  " %
;  % &
}  ' (
}!! 
}"" πÿ
dD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Controllers\Threshold\ThresholdController.cs
	namespace 	
UI
 
. 
Controllers 
. 
	Threshold "
{ 
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (

BasePolicy( 2
)2 3
]3 4
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' ('
ThresholdOptimizationPolicy( C
)C D
]D E
public 

class 
ThresholdController $
:% &

Controller' 1
{ 
private 
const 
string %
InvalidRequestDataMessage 6
=7 8
$str9 P
;P Q
private 
const 
string 
AuthTokenCookieName 0
=1 2
$str3 >
;> ?
private 
readonly !
IThresholdGridService .
_gridService/ ;
;; <
private 
readonly #
IThresholdExportService 0
_exportService1 ?
;? @
private 
readonly 
IOptimizerService *
_optimizerService+ <
;< =
private 
readonly 
ICorrelationService ,
_correlationService- @
;@ A
private 
readonly 
IPermissionService +
_permissionService, >
;> ?
private   
readonly   
ITokenService   &
_tokenService  ' 4
;  4 5
private!! 
readonly!! 
ComponentSettings!! *
_componentSettings!!+ =
;!!= >
private"" 
readonly"" 
ILogger""  
<""  !
ThresholdController""! 4
>""4 5
_logger""6 =
;""= >
private## 
readonly## 
IWebHostEnvironment## ,
_environment##- 9
;##9 :
private$$ 
readonly$$ 
IConfiguration$$ '
_configuration$$( 6
;$$6 7
public33 
ThresholdController33 "
(33" #!
IThresholdGridService44 !
gridService44" -
,44- .#
IThresholdExportService55 #
exportService55$ 1
,551 2
IOptimizerService66 
optimizerService66 .
,66. /
ICorrelationService77 
correlationService77  2
,772 3
IPermissionService88 
permissionService88 0
,880 1
ITokenService99 
tokenService99 &
,99& '
IOptions:: 
<:: 
ComponentSettings:: &
>::& '
componentSettings::( 9
,::9 :
ILogger;; 
<;; 
ThresholdController;; '
>;;' (
logger;;) /
,;;/ 0
IWebHostEnvironment<< 
environment<<  +
,<<+ ,
IConfiguration== 
configuration== (
)==( )
{>> 	
_gridService?? 
=?? 
gridService?? &
????' )
throw??* /
new??0 3!
ArgumentNullException??4 I
(??I J
nameof??J P
(??P Q
gridService??Q \
)??\ ]
)??] ^
;??^ _
_exportService@@ 
=@@ 
exportService@@ *
??@@+ -
throw@@. 3
new@@4 7!
ArgumentNullException@@8 M
(@@M N
nameof@@N T
(@@T U
exportService@@U b
)@@b c
)@@c d
;@@d e
_optimizerServiceAA 
=AA 
optimizerServiceAA  0
??AA1 3
throwAA4 9
newAA: =!
ArgumentNullExceptionAA> S
(AAS T
nameofAAT Z
(AAZ [
optimizerServiceAA[ k
)AAk l
)AAl m
;AAm n
_correlationServiceBB 
=BB  !
correlationServiceBB" 4
??BB5 7
throwBB8 =
newBB> A!
ArgumentNullExceptionBBB W
(BBW X
nameofBBX ^
(BB^ _
correlationServiceBB_ q
)BBq r
)BBr s
;BBs t
_permissionServiceCC 
=CC  
permissionServiceCC! 2
??CC3 5
throwCC6 ;
newCC< ?!
ArgumentNullExceptionCC@ U
(CCU V
nameofCCV \
(CC\ ]
permissionServiceCC] n
)CCn o
)CCo p
;CCp q
_tokenServiceDD 
=DD 
tokenServiceDD (
??DD) +
throwDD, 1
newDD2 5!
ArgumentNullExceptionDD6 K
(DDK L
nameofDDL R
(DDR S
tokenServiceDDS _
)DD_ `
)DD` a
;DDa b
_componentSettingsEE 
=EE  
componentSettingsEE! 2
?EE2 3
.EE3 4
ValueEE4 9
??EE: <
throwEE= B
newEEC F!
ArgumentNullExceptionEEG \
(EE\ ]
nameofEE] c
(EEc d
componentSettingsEEd u
)EEu v
)EEv w
;EEw x
_loggerFF 
=FF 
loggerFF 
??FF 
throwFF  %
newFF& )!
ArgumentNullExceptionFF* ?
(FF? @
nameofFF@ F
(FFF G
loggerFFG M
)FFM N
)FFN O
;FFO P
_environmentGG 
=GG 
environmentGG &
??GG' )
throwGG* /
newGG0 3!
ArgumentNullExceptionGG4 I
(GGI J
nameofGGJ P
(GGP Q
environmentGGQ \
)GG\ ]
)GG] ^
;GG^ _
_configurationHH 
=HH 
configurationHH *
??HH+ -
throwHH. 3
newHH4 7!
ArgumentNullExceptionHH8 M
(HHM N
nameofHHN T
(HHT U
configurationHHU b
)HHb c
)HHc d
;HHd e
}II 	
privateKK 

DictionaryKK 
<KK 
stringKK !
,KK! "
stringKK# )
>KK) **
GetComponentSettingsDictionaryKK+ I
(KKI J
)KKJ K
{LL 	
varMM 
componentSettingsMM !
=MM" #
_componentSettingsMM$ 6
.MM6 7
ComponentNamesMM7 E
??MMF H
newMMI L

DictionaryMMM W
<MMW X
intMMX [
,MM[ \
stringMM] c
>MMc d
(MMd e
)MMe f
;MMf g
returnNN 
componentSettingsNN $
.NN$ %
ToDictionaryNN% 1
(NN1 2
kvpNN2 5
=>NN6 8
kvpNN9 <
.NN< =
KeyNN= @
.NN@ A
ToStringNNA I
(NNI J
)NNJ K
,NNK L
kvpNNM P
=>NNQ S
kvpNNT W
.NNW X
ValueNNX ]
)NN] ^
;NN^ _
}OO 	
privateQQ 

JsonResultQQ 
JsonErrorValidationQQ .
(QQ. /
)QQ/ 0
=>RR 
JsonRR 
(RR 
newRR 
{RR 
errorRR 
=RR  !
trueRR" &
,RR& '
successRR( /
=RR0 1
falseRR2 7
,RR7 8
messageRR9 @
=RRA B%
InvalidRequestDataMessageRRC \
,RR\ ]
	errorCodeRR^ g
=RRh i
$strRRj |
}RR} ~
)RR~ 
;	RR Ä
[XX 	
HttpGetXX	 
]XX 
publicYY 
asyncYY 
TaskYY 
<YY 
IActionResultYY '
>YY' (
IndexYY) .
(YY. /
)YY/ 0
{ZZ 	
ViewBag[[ 
.[[ 
ComponentNames[[ "
=[[# $
_componentSettings[[% 7
.[[7 8
ComponentNames[[8 F
;[[F G2
&PopulateAuthenticationBootstrapForView\\ 2
(\\2 3
)\\3 4
;\\4 5
await]] 2
&PopulateDataExplorerAccessForViewAsync]] 8
(]]8 9
)]]9 :
.]]: ;
ConfigureAwait]]; I
(]]I J
false]]J O
)]]O P
;]]P Q
return^^ 
View^^ 
(^^ 
$str^^ 8
)^^8 9
;^^9 :
}__ 	
[ee 	
HttpGetee	 
]ee 
publicff 
asyncff 
Taskff 
<ff 
IActionResultff '
>ff' ('
CheckDataExplorerPermissionff) D
(ffD E
)ffE F
{gg 	
varhh 
roleIdClaimhh 
=hh 
Userhh "
.hh" #
	FindFirsthh# ,
(hh, -
$strhh- 5
)hh5 6
?hh6 7
.hh7 8
Valuehh8 =
;hh= >
ifii 
(ii 
!ii 
intii 
.ii 
TryParseii 
(ii 
roleIdClaimii )
,ii) *
outii+ .
intii/ 2
roleIdii3 9
)ii9 :
)ii: ;
{jj 
returnkk 
Jsonkk 
(kk 
newkk 
{kk  !
	hasAccesskk" +
=kk, -
falsekk. 3
,kk3 4
	errorCodekk5 >
=kk? @
$strkkA S
}kkT U
)kkU V
;kkV W
}ll 
varnn 
	hasAccessnn 
=nn 
awaitnn !
_permissionServicenn" 4
.oo  
HasScreenAccessAsyncoo %
(oo% &
roleIdoo& ,
,oo, -
ScreenNameConstantsoo. A
.ooA B
DataExplorerooB N
)ooN O
.pp 
ConfigureAwaitpp 
(pp  
falsepp  %
)pp% &
;pp& '
returnrr 
Jsonrr 
(rr 
newrr 
{rr 
	hasAccessrr '
,rr' (
	errorCoderr) 2
=rr3 4
(rr5 6
stringrr6 <
?rr< =
)rr= >
nullrr> B
}rrC D
)rrD E
;rrE F
}ss 	
[yy 	
HttpGetyy	 
]yy 
publiczz 

JsonResultzz 
GetPldsFolderszz (
(zz( )
)zz) *
{{{ 	
_logger|| 
.|| 
LogDebug|| 
(|| 
$str|| B
)||B C
;||C D
var}} 
folders}} 
=}} 
_gridService}} &
.}}& '
GetPldsFolders}}' 5
(}}5 6
)}}6 7
;}}7 8
return~~ 
Json~~ 
(~~ 
folders~~ 
)~~  
;~~  !
} 	
[
ÜÜ 	
HttpPost
ÜÜ	 
]
ÜÜ 
public
áá 
async
áá 
Task
áá 
<
áá 
IActionResult
áá '
>
áá' (
GetDropdownData
áá) 8
(
áá8 9
string
áá9 ?
	modelName
áá@ I
)
ááI J
{
àà 	
_logger
ââ 
.
ââ 
LogDebug
ââ 
(
ââ 
$str
ââ [
,
ââ[ \
	modelName
ââ] f
)
ââf g
;
ââg h
var
ää 
result
ää 
=
ää 
await
ää 
_gridService
ää +
.
ää+ ,"
GetDropdownDataAsync
ää, @
(
ää@ A
	modelName
ääA J
)
ääJ K
.
ääK L
ConfigureAwait
ääL Z
(
ääZ [
false
ää[ `
)
ää` a
;
ääa b
if
ãã 
(
ãã 
result
ãã 
.
ãã 
VBS
ãã 
.
ãã 
Count
ãã  
==
ãã! #
$num
ãã$ %
&&
ãã& (
result
ãã) /
.
ãã/ 0
	Threshold
ãã0 9
.
ãã9 :
Count
ãã: ?
==
ãã@ B
$num
ããC D
&&
ããE G
result
ããH N
.
ããN O
Coefficients
ããO [
.
ãã[ \
Count
ãã\ a
==
ããb d
$num
ããe f
&&
ããg i
result
ããj p
.
ããp q#
LeakDetectionPeriodsããq Ö
.ããÖ Ü
CountããÜ ã
==ããå é
$numããè ê
)ããê ë
{
åå 
_logger
çç 
.
çç 
LogInformation
çç &
(
çç& '
$str
çç' `
,
çç` a
	modelName
ççb k
)
ççk l
;
ççl m
return
éé 
Json
éé 
(
éé 
new
éé 
{
éé  !
error
éé" '
=
éé( )
$str
éé* H
,
ééH I
	errorCode
ééJ S
=
ééT U
$str
ééV a
}
ééb c
)
ééc d
;
ééd e
}
èè 
return
ëë 
Json
ëë 
(
ëë 
new
ëë 
{
íí 
VBS
ìì 
=
ìì 
result
ìì 
.
ìì 
VBS
ìì  
,
ìì  !
	Threshold
îî 
=
îî 
result
îî "
.
îî" #
	Threshold
îî# ,
,
îî, -
Coefficients
ïï 
=
ïï 
result
ïï %
.
ïï% &
Coefficients
ïï& 2
,
ïï2 3"
LeakDetectionPeriods
ññ $
=
ññ% &
result
ññ' -
.
ññ- ."
LeakDetectionPeriods
ññ. B
,
ññB C
AllDataByClass
óó 
=
óó  
result
óó! '
.
óó' (
AllDataByClass
óó( 6
}
òò 
)
òò 
;
òò 
}
ôô 	
[
¢¢ 	
HttpPost
¢¢	 
]
¢¢ 
public
££ 
async
££ 
Task
££ 
<
££ 
IActionResult
££ '
>
££' (
GetShowGrid
££) 4
(
££4 5
string
££5 ;
model
££< A
,
££A B
string
££C I
vbs
££J M
,
££M N
string
££O U
	vbsNumber
££V _
)
££_ `
{
§§ 	
_logger
•• 
.
•• 
LogDebug
•• 
(
•• 
$str
•• l
,
••l m
model
¶¶ 
,
¶¶ 
vbs
¶¶ 
,
¶¶ 
	vbsNumber
¶¶ %
)
¶¶% &
;
¶¶& '
var
ßß #
componentSettingsDict
ßß %
=
ßß& ',
GetComponentSettingsDictionary
ßß( F
(
ßßF G
)
ßßG H
;
ßßH I
var
®® 
result
®® 
=
®® 
await
®® 
_gridService
®® +
.
®®+ ,
GetShowGridAsync
®®, <
(
®®< =
model
®®= B
,
®®B C
vbs
®®D G
,
®®G H
	vbsNumber
®®I R
,
®®R S#
componentSettingsDict
®®T i
)
®®i j
.
©© 
ConfigureAwait
©© 
(
©©  
false
©©  %
)
©©% &
;
©©& '
return
™™ 
Json
™™ 
(
™™ 
new
™™ 
{
™™ 
data
™™ "
=
™™# $
result
™™% +
.
™™+ ,
Data
™™, 0
,
™™0 1
	datesData
™™2 ;
=
™™< =
result
™™> D
.
™™D E
	DatesData
™™E N
,
™™N O

ignoreCors
™™P Z
=
™™[ \
result
™™] c
.
™™c d

IgnoreCors
™™d n
}
™™o p
)
™™p q
;
™™q r
}
´´ 	
[
¥¥ 	
HttpPost
¥¥	 
]
¥¥ 
public
µµ 
async
µµ 
Task
µµ 
<
µµ 
IActionResult
µµ '
>
µµ' ( 
SubmitSelectedData
µµ) ;
(
µµ; <
string
µµ< B
model
µµC H
,
µµH I
string
µµJ P
vbs
µµQ T
,
µµT U
string
µµV \
selectedData
µµ] i
)
µµi j
{
∂∂ 	
var
∑∑ 
userName
∑∑ 
=
∑∑ 
User
∑∑ 
.
∑∑  
Identity
∑∑  (
?
∑∑( )
.
∑∑) *
Name
∑∑* .
??
∑∑/ 1
$str
∑∑2 :
;
∑∑: ;
var
∏∏ 
currentRoleName
∏∏ 
=
∏∏  !
User
∏∏" &
.
∏∏& '
	FindFirst
∏∏' 0
(
∏∏0 1
$str
∏∏1 ;
)
∏∏; <
?
∏∏< =
.
∏∏= >
Value
∏∏> C
??
∏∏D F
$str
∏∏G P
;
∏∏P Q
var
∫∫ #
componentSettingsDict
∫∫ %
=
∫∫& ',
GetComponentSettingsDictionary
∫∫( F
(
∫∫F G
)
∫∫G H
;
∫∫H I
var
ªª 
result
ªª 
=
ªª 
await
ªª 
_exportService
ªª -
.
ªª- .%
SubmitSelectedDataAsync
ªª. E
(
ªªE F
model
ªªF K
,
ªªK L
vbs
ªªM P
,
ªªP Q
selectedData
ªªR ^
,
ªª^ _#
componentSettingsDict
ªª` u
)
ªªu v
.
ºº 
ConfigureAwait
ºº 
(
ºº  
false
ºº  %
)
ºº% &
;
ºº& '
if
ææ 
(
ææ 
result
ææ 
.
ææ 
Success
ææ 
)
ææ 
{
øø 
_logger
¿¿ 
.
¿¿ 
LogInformation
¿¿ &
(
¿¿& '
$str¿¿' á
,¿¿á à
userName
¡¡ 
,
¡¡ 
currentRoleName
¡¡ -
,
¡¡- .
model
¡¡/ 4
,
¡¡4 5
vbs
¡¡6 9
)
¡¡9 :
;
¡¡: ;
return
¬¬ 
Json
¬¬ 
(
¬¬ 
new
¬¬ 
{
¬¬  !
success
¬¬" )
=
¬¬* +
true
¬¬, 0
,
¬¬0 1
message
¬¬2 9
=
¬¬: ;
result
¬¬< B
.
¬¬B C
Message
¬¬C J
}
¬¬K L
)
¬¬L M
;
¬¬M N
}
√√ 
_logger
≈≈ 
.
≈≈ 

LogWarning
≈≈ 
(
≈≈ 
$str
≈≈ `
,
≈≈` a
model
≈≈b g
,
≈≈g h
vbs
≈≈i l
,
≈≈l m
result
≈≈n t
.
≈≈t u
Error
≈≈u z
)
≈≈z {
;
≈≈{ |
return
∆∆ 
Json
∆∆ 
(
∆∆ 
new
∆∆ 
{
∆∆ 
success
∆∆ %
=
∆∆& '
false
∆∆( -
,
∆∆- .
error
∆∆/ 4
=
∆∆5 6
result
∆∆7 =
.
∆∆= >
Error
∆∆> C
,
∆∆C D
message
∆∆E L
=
∆∆M N
result
∆∆O U
.
∆∆U V
Error
∆∆V [
,
∆∆[ \
	errorCode
∆∆] f
=
∆∆g h
$str∆∆i Ç
}∆∆É Ñ
)∆∆Ñ Ö
;∆∆Ö Ü
}
«« 	
[
ŒŒ 	
HttpPost
ŒŒ	 
]
ŒŒ 
public
œœ 
async
œœ 
Task
œœ 
<
œœ 
IActionResult
œœ '
>
œœ' (
RunWhatIfData
œœ) 6
(
œœ6 7"
RunWhatIfDataRequest
œœ7 K
request
œœL S
)
œœS T
{
–– 	
if
—— 
(
—— 
request
—— 
==
—— 
null
—— 
)
——  
{
““ 
return
”” !
JsonErrorValidation
”” *
(
””* +
)
””+ ,
;
””, -
}
‘‘ 
if
÷÷ 
(
÷÷ 
!
÷÷ 

ModelState
÷÷ 
.
÷÷ 
IsValid
÷÷ #
)
÷÷# $
{
◊◊ 
return
ÿÿ !
JsonErrorValidation
ÿÿ *
(
ÿÿ* +
)
ÿÿ+ ,
;
ÿÿ, -
}
ŸŸ 
var
€€ 
result
€€ 
=
€€ 
await
€€ 
_optimizerService
€€ 0
.
€€0 1 
RunWhatIfDataAsync
€€1 C
(
€€C D
request
€€D K
)
€€K L
.
€€L M
ConfigureAwait
€€M [
(
€€[ \
false
€€\ a
)
€€a b
;
€€b c
if
‹‹ 
(
‹‹ 
result
‹‹ 
.
‹‹ 
Success
‹‹ 
)
‹‹ 
{
›› 
return
ﬁﬁ 
Json
ﬁﬁ 
(
ﬁﬁ 
new
ﬁﬁ 
{
ﬁﬁ  !
success
ﬁﬁ" )
=
ﬁﬁ* +
true
ﬁﬁ, 0
,
ﬁﬁ0 1
data1
ﬁﬁ2 7
=
ﬁﬁ8 9
result
ﬁﬁ: @
.
ﬁﬁ@ A
Data1
ﬁﬁA F
}
ﬁﬁG H
)
ﬁﬁH I
;
ﬁﬁI J
}
ﬂﬂ 
return
·· 
Json
·· 
(
·· 
new
·· 
{
·· 
error
·· #
=
··$ %
true
··& *
,
··* +
success
··, 3
=
··4 5
false
··6 ;
,
··; <
message
··= D
=
··E F
result
··G M
.
··M N
ErrorMessage
··N Z
,
··Z [
	errorCode
··\ e
=
··f g
$str··h Å
}··Ç É
)··É Ñ
;··Ñ Ö
}
‚‚ 	
[
ÈÈ 	
HttpPost
ÈÈ	 
]
ÈÈ 
public
ÍÍ 
async
ÍÍ 
Task
ÍÍ 
<
ÍÍ 
IActionResult
ÍÍ '
>
ÍÍ' (
CreateBatchFile
ÍÍ) 8
(
ÍÍ8 9$
CreateBatchFileRequest
ÍÍ9 O
request
ÍÍP W
)
ÍÍW X
{
ÎÎ 	
if
ÏÏ 
(
ÏÏ 
request
ÏÏ 
==
ÏÏ 
null
ÏÏ 
)
ÏÏ  
{
ÌÌ 
return
ÓÓ !
JsonErrorValidation
ÓÓ *
(
ÓÓ* +
)
ÓÓ+ ,
;
ÓÓ, -
}
ÔÔ 
if
ÒÒ 
(
ÒÒ 
!
ÒÒ 

ModelState
ÒÒ 
.
ÒÒ 
IsValid
ÒÒ #
)
ÒÒ# $
{
ÚÚ 
return
ÛÛ !
JsonErrorValidation
ÛÛ *
(
ÛÛ* +
)
ÛÛ+ ,
;
ÛÛ, -
}
ÙÙ 
var
ˆˆ 
result
ˆˆ 
=
ˆˆ 
await
ˆˆ 
_optimizerService
ˆˆ 0
.
ˆˆ0 1"
CreateBatchFileAsync
ˆˆ1 E
(
ˆˆE F
request
ˆˆF M
)
ˆˆM N
.
ˆˆN O
ConfigureAwait
ˆˆO ]
(
ˆˆ] ^
false
ˆˆ^ c
)
ˆˆc d
;
ˆˆd e
if
˜˜ 
(
˜˜ 
result
˜˜ 
.
˜˜ 
Success
˜˜ 
)
˜˜ 
{
¯¯ 
return
˘˘ 
Json
˘˘ 
(
˘˘ 
new
˘˘ 
{
˘˘  !
success
˘˘" )
=
˘˘* +
true
˘˘, 0
,
˘˘0 1
data
˘˘2 6
=
˘˘7 8
result
˘˘9 ?
.
˘˘? @
Data
˘˘@ D
}
˘˘E F
)
˘˘F G
;
˘˘G H
}
˙˙ 
_logger
¸¸ 
.
¸¸ 

LogWarning
¸¸ 
(
¸¸ 
$str
¸¸ j
,
¸¸j k
request
˝˝ 
.
˝˝ 
Model
˝˝ 
,
˝˝ 
request
˝˝ &
.
˝˝& '
	VbsNumber
˝˝' 0
,
˝˝0 1
result
˝˝2 8
.
˝˝8 9
Message
˝˝9 @
)
˝˝@ A
;
˝˝A B
return
˛˛ 
Json
˛˛ 
(
˛˛ 
new
˛˛ 
{
˛˛ 
error
˛˛ #
=
˛˛$ %
true
˛˛& *
,
˛˛* +
success
˛˛, 3
=
˛˛4 5
false
˛˛6 ;
,
˛˛; <
message
˛˛= D
=
˛˛E F
result
˛˛G M
.
˛˛M N
Message
˛˛N U
,
˛˛U V
	errorCode
˛˛W `
=
˛˛a b
$str
˛˛c |
}
˛˛} ~
)
˛˛~ 
;˛˛ Ä
}
ˇˇ 	
[
ää 	
HttpPost
ää	 
]
ää 
[
ãã 	!
SupportedOSPlatform
ãã	 
(
ãã 
$str
ãã &
)
ãã& '
]
ãã' (
public
åå 
async
åå 
Task
åå 
<
åå 
IActionResult
åå '
>
åå' (
GetOptimizer
åå) 5
(
åå5 6
string
åå6 <
model
åå= B
,
ååB C
string
ååD J
	vbsNumber
ååK T
,
ååT U
string
ååV \
vbsName
åå] d
,
ååd e
string
ååf l
timeIntervals
ååm z
,
ååz {
stringåå| Ç!
persistenceValuesååÉ î
)ååî ï
{
çç 	
var
éé 
request
éé 
=
éé 
new
éé !
GetOptimizerRequest
éé 1
{
èè 
Model
êê 
=
êê 
model
êê 
,
êê 
	VbsNumber
ëë 
=
ëë 
	vbsNumber
ëë %
,
ëë% &
VbsName
íí 
=
íí 
vbsName
íí !
,
íí! "
TimeIntervals
ìì 
=
ìì 
timeIntervals
ìì  -
,
ìì- .
PersistenceValues
îî !
=
îî" #
persistenceValues
îî$ 5
}
ïï 
;
ïï 
var
óó 
result
óó 
=
óó 
await
óó 
_optimizerService
óó 0
.
óó0 1
GetOptimizerAsync
óó1 B
(
óóB C
request
óóC J
)
óóJ K
.
óóK L
ConfigureAwait
óóL Z
(
óóZ [
false
óó[ `
)
óó` a
;
óóa b
if
òò 
(
òò 
result
òò 
.
òò 
Success
òò 
)
òò 
{
ôô 
return
öö 
Json
öö 
(
öö 
new
öö 
{
öö  !
success
öö" )
=
öö* +
true
öö, 0
,
öö0 1
data
öö2 6
=
öö7 8
result
öö9 ?
.
öö? @
Data
öö@ D
}
ööE F
)
ööF G
;
ööG H
}
õõ 
_logger
ùù 
.
ùù 
LogError
ùù 
(
ùù 
$str
ùù ]
,
ùù] ^
model
ûû 
,
ûû 
	vbsNumber
ûû  
,
ûû  !
result
ûû" (
.
ûû( )
Message
ûû) 0
)
ûû0 1
;
ûû1 2
return
üü 
Json
üü 
(
üü 
new
üü 
{
üü 
error
üü #
=
üü$ %
true
üü& *
,
üü* +
success
üü, 3
=
üü4 5
false
üü6 ;
,
üü; <
message
üü= D
=
üüE F
result
üüG M
.
üüM N
Message
üüN U
,
üüU V
	errorCode
üüW `
=
üüa b
$str
üüc |
}
üü} ~
)
üü~ 
;üü Ä
}
†† 	
[
©© 	
HttpPost
©©	 
]
©© 
public
™™ 
async
™™ 
Task
™™ 
<
™™ 
IActionResult
™™ '
>
™™' (
KWDUpdation
™™) 4
(
™™4 5
string
™™5 ;
model
™™< A
,
™™A B
string
™™C I
vbs
™™J M
,
™™M N
string
™™O U
selectedData
™™V b
)
™™b c
{
´´ 	
var
¨¨ 
userName
¨¨ 
=
¨¨ 
User
¨¨ 
.
¨¨  
Identity
¨¨  (
?
¨¨( )
.
¨¨) *
Name
¨¨* .
??
¨¨/ 1
$str
¨¨2 :
;
¨¨: ;
var
≠≠ 
currentRoleName
≠≠ 
=
≠≠  !
User
≠≠" &
.
≠≠& '
	FindFirst
≠≠' 0
(
≠≠0 1
$str
≠≠1 ;
)
≠≠; <
?
≠≠< =
.
≠≠= >
Value
≠≠> C
??
≠≠D F
$str
≠≠G P
;
≠≠P Q
var
ØØ #
componentSettingsDict
ØØ %
=
ØØ& ',
GetComponentSettingsDictionary
ØØ( F
(
ØØF G
)
ØØG H
;
ØØH I
var
∞∞ 
result
∞∞ 
=
∞∞ 
await
∞∞ 
_exportService
∞∞ -
.
∞∞- .
KWDUpdationAsync
∞∞. >
(
∞∞> ?
model
∞∞? D
,
∞∞D E
vbs
∞∞F I
,
∞∞I J
selectedData
∞∞K W
,
∞∞W X#
componentSettingsDict
∞∞Y n
)
∞∞n o
.
±± 
ConfigureAwait
±± 
(
±±  
false
±±  %
)
±±% &
;
±±& '
if
≥≥ 
(
≥≥ 
result
≥≥ 
.
≥≥ 
Success
≥≥ 
)
≥≥ 
{
¥¥ 
_logger
µµ 
.
µµ 
LogInformation
µµ &
(
µµ& '
$strµµ' Ö
,µµÖ Ü
userName
∂∂ 
,
∂∂ 
currentRoleName
∂∂ -
,
∂∂- .
model
∂∂/ 4
,
∂∂4 5
vbs
∂∂6 9
)
∂∂9 :
;
∂∂: ;
return
∑∑ 
Json
∑∑ 
(
∑∑ 
new
∑∑ 
{
∑∑  !
success
∑∑" )
=
∑∑* +
true
∑∑, 0
,
∑∑0 1
message
∑∑2 9
=
∑∑: ;
result
∑∑< B
.
∑∑B C
Message
∑∑C J
}
∑∑K L
)
∑∑L M
;
∑∑M N
}
∏∏ 
_logger
∫∫ 
.
∫∫ 

LogWarning
∫∫ 
(
∫∫ 
$str
∫∫ [
,
∫∫[ \
model
∫∫] b
,
∫∫b c
vbs
∫∫d g
,
∫∫g h
result
∫∫i o
.
∫∫o p
Message
∫∫p w
)
∫∫w x
;
∫∫x y
return
ªª 
Json
ªª 
(
ªª 
new
ªª 
{
ªª 
error
ªª #
=
ªª$ %
true
ªª& *
,
ªª* +
success
ªª, 3
=
ªª4 5
false
ªª6 ;
,
ªª; <
message
ªª= D
=
ªªE F
result
ªªG M
.
ªªM N
Message
ªªN U
,
ªªU V
	errorCode
ªªW `
=
ªªa b
$str
ªªc |
}
ªª} ~
)
ªª~ 
;ªª Ä
}
ºº 	
[
√√ 	
HttpPost
√√	 
]
√√ 
public
ƒƒ 
async
ƒƒ 
Task
ƒƒ 
<
ƒƒ 
IActionResult
ƒƒ '
>
ƒƒ' (!
GetFilesUpdatedData
ƒƒ) <
(
ƒƒ< =(
GetFilesUpdatedDataRequest
ƒƒ= W
request
ƒƒX _
)
ƒƒ_ `
{
≈≈ 	
if
∆∆ 
(
∆∆ 
request
∆∆ 
==
∆∆ 
null
∆∆ 
)
∆∆  
{
«« 
return
»» !
JsonErrorValidation
»» *
(
»»* +
)
»»+ ,
;
»», -
}
…… 
if
ÀÀ 
(
ÀÀ 
!
ÀÀ 

ModelState
ÀÀ 
.
ÀÀ 
IsValid
ÀÀ #
)
ÀÀ# $
{
ÃÃ 
return
ÕÕ !
JsonErrorValidation
ÕÕ *
(
ÕÕ* +
)
ÕÕ+ ,
;
ÕÕ, -
}
ŒŒ 
_logger
–– 
.
–– 
LogDebug
–– 
(
–– 
$str
–– ]
,
––] ^
request
––_ f
.
––f g
Model
––g l
,
––l m
request
––n u
.
––u v
VbsNo
––v {
)
––{ |
;
––| }
var
—— 
result
—— 
=
—— 
await
—— 
_optimizerService
—— 0
.
——0 1&
GetFilesUpdatedDataAsync
——1 I
(
——I J
request
——J Q
)
——Q R
.
——R S
ConfigureAwait
——S a
(
——a b
false
——b g
)
——g h
;
——h i
return
““ 
Json
““ 
(
““ 
new
““ 
{
““ 
success
““ %
=
““& '
result
““( .
.
““. /
Success
““/ 6
,
““6 7
data1
““8 =
=
““> ?
result
““@ F
.
““F G
Data1
““G L
,
““L M
message
““N U
=
““V W
result
““X ^
.
““^ _
Message
““_ f
}
““g h
)
““h i
;
““i j
}
”” 	
[
‹‹ 	
HttpPost
‹‹	 
]
‹‹ 
public
›› 
async
›› 
Task
›› 
<
›› 
IActionResult
›› '
>
››' (

AlarmCount
››) 3
(
››3 4
string
››4 :
model
››; @
,
››@ A
string
››B H
	vbsNumber
››I R
,
››R S
List
››T X
<
››X Y
string
››Y _
>
››_ `
selectedData
››a m
)
››m n
{
ﬁﬁ 	
_logger
ﬂﬂ 
.
ﬂﬂ 
LogInformation
ﬂﬂ "
(
ﬂﬂ" #
$strﬂﬂ# Ü
,ﬂﬂÜ á
model
‡‡ 
,
‡‡ 
	vbsNumber
‡‡  
,
‡‡  !
selectedData
‡‡" .
?
‡‡. /
.
‡‡/ 0
Count
‡‡0 5
??
‡‡6 8
$num
‡‡9 :
)
‡‡: ;
;
‡‡; <
if
‚‚ 
(
‚‚ 
!
‚‚ 

ModelState
‚‚ 
.
‚‚ 
IsValid
‚‚ #
)
‚‚# $
{
„„ 
_logger
‰‰ 
.
‰‰ 

LogWarning
‰‰ "
(
‰‰" #
$str
‰‰# P
)
‰‰P Q
;
‰‰Q R
return
ÂÂ !
JsonErrorValidation
ÂÂ *
(
ÂÂ* +
)
ÂÂ+ ,
;
ÂÂ, -
}
ÊÊ 
if
ËË 
(
ËË 
selectedData
ËË 
==
ËË 
null
ËË  $
)
ËË$ %
{
ÈÈ 
_logger
ÍÍ 
.
ÍÍ 
LogError
ÍÍ  
(
ÍÍ  !
$str
ÍÍ! p
,
ÍÍp q
model
ÍÍr w
,
ÍÍw x
	vbsNumberÍÍy Ç
)ÍÍÇ É
;ÍÍÉ Ñ
return
ÎÎ !
JsonErrorValidation
ÎÎ *
(
ÎÎ* +
)
ÎÎ+ ,
;
ÎÎ, -
}
ÏÏ 
var
ÓÓ 
result
ÓÓ 
=
ÓÓ 
await
ÓÓ 
_optimizerService
ÓÓ 0
.
ÓÓ0 1
AlarmCountAsync
ÓÓ1 @
(
ÓÓ@ A
model
ÓÓA F
,
ÓÓF G
	vbsNumber
ÓÓH Q
,
ÓÓQ R
selectedData
ÓÓS _
)
ÓÓ_ `
.
ÓÓ` a
ConfigureAwait
ÓÓa o
(
ÓÓo p
false
ÓÓp u
)
ÓÓu v
;
ÓÓv w
if
ÔÔ 
(
ÔÔ 
result
ÔÔ 
.
ÔÔ 
Success
ÔÔ 
)
ÔÔ 
{
 
_logger
ÒÒ 
.
ÒÒ 
LogInformation
ÒÒ &
(
ÒÒ& '
$str
ÒÒ' z
,
ÒÒz {
model
ÚÚ 
,
ÚÚ 
	vbsNumber
ÚÚ $
)
ÚÚ$ %
;
ÚÚ% &
return
ÛÛ 
Json
ÛÛ 
(
ÛÛ 
new
ÛÛ 
{
ÛÛ  !
success
ÛÛ" )
=
ÛÛ* +
true
ÛÛ, 0
,
ÛÛ0 1
data
ÛÛ2 6
=
ÛÛ7 8
result
ÛÛ9 ?
.
ÛÛ? @
Data
ÛÛ@ D
}
ÛÛE F
)
ÛÛF G
;
ÛÛG H
}
ÙÙ 
_logger
ˆˆ 
.
ˆˆ 

LogWarning
ˆˆ 
(
ˆˆ 
$str
ˆˆ w
,
ˆˆw x
model
˜˜ 
,
˜˜ 
	vbsNumber
˜˜  
,
˜˜  !
result
˜˜" (
.
˜˜( )
Error
˜˜) .
)
˜˜. /
;
˜˜/ 0
return
¯¯ 
Json
¯¯ 
(
¯¯ 
new
¯¯ 
{
¯¯ 
success
¯¯ %
=
¯¯& '
false
¯¯( -
,
¯¯- .
error
¯¯/ 4
=
¯¯5 6
result
¯¯7 =
.
¯¯= >
Error
¯¯> C
,
¯¯C D
message
¯¯E L
=
¯¯M N
result
¯¯O U
.
¯¯U V
Error
¯¯V [
,
¯¯[ \
	errorCode
¯¯] f
=
¯¯g h
$str¯¯i Ç
}¯¯É Ñ
)¯¯Ñ Ö
;¯¯Ö Ü
}
˘˘ 	
[
ÇÇ 	
HttpPost
ÇÇ	 
]
ÇÇ 
[
ÉÉ 	!
SupportedOSPlatform
ÉÉ	 
(
ÉÉ 
$str
ÉÉ &
)
ÉÉ& '
]
ÉÉ' (
public
ÑÑ 
async
ÑÑ 
Task
ÑÑ 
<
ÑÑ 
IActionResult
ÑÑ '
>
ÑÑ' (
GetCorrelation
ÑÑ) 7
(
ÑÑ7 8
string
ÑÑ8 >
model
ÑÑ? D
,
ÑÑD E
string
ÑÑF L
vbsName
ÑÑM T
,
ÑÑT U
string
ÑÑV \
vbsNo
ÑÑ] b
)
ÑÑb c
{
ÖÖ 	
_logger
ÜÜ 
.
ÜÜ 
LogInformation
ÜÜ "
(
ÜÜ" #
$str
ÜÜ# y
,
ÜÜy z
model
áá 
,
áá 
vbsName
áá 
,
áá 
vbsNo
áá  %
)
áá% &
;
áá& '
var
ââ 
result
ââ 
=
ââ 
await
ââ !
_correlationService
ââ 2
.
ââ2 3!
GetCorrelationAsync
ââ3 F
(
ââF G
model
ââG L
,
ââL M
vbsName
ââN U
,
ââU V
vbsNo
ââW \
)
ââ\ ]
.
ââ] ^
ConfigureAwait
ââ^ l
(
ââl m
false
ââm r
)
ââr s
;
ââs t
if
ää 
(
ää 
result
ää 
.
ää 
Success
ää 
)
ää 
{
ãã 
_logger
åå 
.
åå 
LogInformation
åå &
(
åå& '
$str
åå' }
,
åå} ~
model
çç 
,
çç 
vbsName
çç "
)
çç" #
;
çç# $
return
éé 
Json
éé 
(
éé 
new
éé 
{
éé  !
success
éé" )
=
éé* +
true
éé, 0
,
éé0 1
correlationValues
éé2 C
=
ééD E
result
ééF L
.
ééL M
CorrelationValues
ééM ^
}
éé_ `
)
éé` a
;
ééa b
}
èè 
_logger
ëë 
.
ëë 

LogWarning
ëë 
(
ëë 
$str
ëë {
,
ëë{ |
model
íí 
,
íí 
vbsName
íí 
,
íí 
result
íí  &
.
íí& '
Message
íí' .
)
íí. /
;
íí/ 0
return
ìì 
Json
ìì 
(
ìì 
new
ìì 
{
ìì 
success
ìì %
=
ìì& '
false
ìì( -
,
ìì- .
error
ìì/ 4
=
ìì5 6
result
ìì7 =
.
ìì= >
Message
ìì> E
,
ììE F
message
ììG N
=
ììO P
result
ììQ W
.
ììW X
Message
ììX _
,
ìì_ `
	errorCode
ììa j
=
ììk l
$strììm Ü
}ììá à
)ììà â
;ììâ ä
}
îî 	
[
ûû 	
HttpPost
ûû	 
]
ûû 
public
üü 
async
üü 
Task
üü 
<
üü 
IActionResult
üü '
>
üü' (
SaveCorrelation
üü) 8
(
üü8 9
string
üü9 ?
model
üü@ E
,
üüE F
string
üüG M
vbsName
üüN U
,
üüU V
string
üüW ]
vbsNo
üü^ c
,
üüc d
string
üüe k#
correlatedComponentsüül Ä
)üüÄ Å
{
†† 	
_logger
°° 
.
°° 
LogInformation
°° "
(
°°" #
$str
°°# z
,
°°z {
model
¢¢ 
,
¢¢ 
vbsName
¢¢ 
,
¢¢ 
vbsNo
¢¢  %
)
¢¢% &
;
¢¢& '
var
§§ 
result
§§ 
=
§§ 
await
§§ !
_correlationService
§§ 2
.
§§2 3"
SaveCorrelationAsync
§§3 G
(
§§G H
model
§§H M
,
§§M N
vbsName
§§O V
,
§§V W
vbsNo
§§X ]
,
§§] ^"
correlatedComponents
§§_ s
)
§§s t
.
•• 
ConfigureAwait
•• 
(
••  
false
••  %
)
••% &
;
••& '
if
¶¶ 
(
¶¶ 
result
¶¶ 
.
¶¶ 
Success
¶¶ 
)
¶¶ 
{
ßß 
_logger
®® 
.
®® 
LogInformation
®® &
(
®®& '
$str
®®' y
,
®®y z
model
©© 
,
©© 
vbsName
©© "
)
©©" #
;
©©# $
return
™™ 
Json
™™ 
(
™™ 
new
™™ 
{
™™  !
success
™™" )
=
™™* +
true
™™, 0
,
™™0 1
message
™™2 9
=
™™: ;
result
™™< B
.
™™B C
Message
™™C J
}
™™K L
)
™™L M
;
™™M N
}
´´ 
_logger
≠≠ 
.
≠≠ 

LogWarning
≠≠ 
(
≠≠ 
$str
≠≠ x
,
≠≠x y
model
ÆÆ 
,
ÆÆ 
vbsName
ÆÆ 
,
ÆÆ 
result
ÆÆ  &
.
ÆÆ& '
Message
ÆÆ' .
)
ÆÆ. /
;
ÆÆ/ 0
return
ØØ 
Json
ØØ 
(
ØØ 
new
ØØ 
{
ØØ 
success
ØØ %
=
ØØ& '
false
ØØ( -
,
ØØ- .
error
ØØ/ 4
=
ØØ5 6
result
ØØ7 =
.
ØØ= >
Message
ØØ> E
,
ØØE F
message
ØØG N
=
ØØO P
result
ØØQ W
.
ØØW X
Message
ØØX _
,
ØØ_ `
	errorCode
ØØa j
=
ØØk l
$strØØm Ü
}ØØá à
)ØØà â
;ØØâ ä
}
∞∞ 	
private
∂∂ 
void
∂∂ 4
&PopulateAuthenticationBootstrapForView
∂∂ ;
(
∂∂; <
)
∂∂< =
{
∑∑ 	
var
∏∏ 
token
∏∏ 
=
∏∏ 
_tokenService
∏∏ %
.
∏∏% &
ExtractToken
∏∏& 2
(
∏∏2 3
Request
∏∏3 :
)
∏∏: ;
;
∏∏; < 
SetAuthTokenCookie
ππ 
(
ππ 
token
ππ $
)
ππ$ %
;
ππ% &
}
∫∫ 	
private
ºº 
async
ºº 
Task
ºº 4
&PopulateDataExplorerAccessForViewAsync
ºº A
(
ººA B
)
ººB C
{
ΩΩ 	
var
ææ 
roleIdClaim
ææ 
=
ææ 
User
ææ "
.
ææ" #
	FindFirst
ææ# ,
(
ææ, -
$str
ææ- 5
)
ææ5 6
?
ææ6 7
.
ææ7 8
Value
ææ8 =
;
ææ= >
if
øø 
(
øø 
int
øø 
.
øø 
TryParse
øø 
(
øø 
roleIdClaim
øø (
,
øø( )
out
øø* -
int
øø. 1
roleId
øø2 8
)
øø8 9
)
øø9 :
{
¿¿ 
ViewBag
¡¡ 
.
¡¡ #
CanAccessDataExplorer
¡¡ -
=
¡¡. /
await
¡¡0 5 
_permissionService
¡¡6 H
.
¬¬ "
HasScreenAccessAsync
¬¬ )
(
¬¬) *
roleId
¬¬* 0
,
¬¬0 1!
ScreenNameConstants
¬¬2 E
.
¬¬E F
DataExplorer
¬¬F R
)
¬¬R S
.
√√ 
ConfigureAwait
√√ #
(
√√# $
false
√√$ )
)
√√) *
;
√√* +
}
ƒƒ 
else
≈≈ 
{
∆∆ 
ViewBag
«« 
.
«« #
CanAccessDataExplorer
«« -
=
««. /
false
««0 5
;
««5 6
}
»» 
}
…… 	
private
ÀÀ 
void
ÀÀ  
SetAuthTokenCookie
ÀÀ '
(
ÀÀ' (
string
ÀÀ( .
?
ÀÀ. /
token
ÀÀ0 5
)
ÀÀ5 6
{
ÃÃ 	
if
ÕÕ 
(
ÕÕ 
string
ÕÕ 
.
ÕÕ  
IsNullOrWhiteSpace
ÕÕ )
(
ÕÕ) *
token
ÕÕ* /
)
ÕÕ/ 0
)
ÕÕ0 1
{
ŒŒ 
return
œœ 
;
œœ 
}
–– 
var
““ #
requireSecureOverride
““ %
=
““& '
_configuration
““( 6
.
““6 7
GetValue
““7 ?
<
““? @
bool
““@ D
?
““D E
>
““E F
(
““F G
$str
““G f
)
““f g
;
““g h
var
”” 
cookieOptions
”” 
=
”” 
new
””  #
CookieOptions
””$ 1
{
‘‘ 
HttpOnly
’’ 
=
’’ 
true
’’ 
,
’’  
Secure
÷÷ 
=
÷÷ #
requireSecureOverride
÷÷ .
??
÷÷/ 1
!
÷÷2 3
_environment
÷÷3 ?
.
÷÷? @
IsDevelopment
÷÷@ M
(
÷÷M N
)
÷÷N O
,
÷÷O P
SameSite
◊◊ 
=
◊◊ 
SameSiteMode
◊◊ '
.
◊◊' (
Lax
◊◊( +
,
◊◊+ ,
IsEssential
ÿÿ 
=
ÿÿ 
true
ÿÿ "
,
ÿÿ" #
Path
ŸŸ 
=
ŸŸ 
$str
ŸŸ 
}
⁄⁄ 
;
⁄⁄ 
Response
‹‹ 
.
‹‹ 
Cookies
‹‹ 
.
‹‹ 
Append
‹‹ #
(
‹‹# $!
AuthTokenCookieName
‹‹$ 7
,
‹‹7 8
token
‹‹9 >
,
‹‹> ?
cookieOptions
‹‹@ M
)
‹‹M N
;
‹‹N O
}
›› 	
}
ﬁﬁ 
}ﬂﬂ în
`D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Controllers\Security\ScreenController.cs
	namespace 	!
ThresholdOptimization
 
.  
Controllers  +
.+ ,
Security, 4
{		 
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (

BasePolicy( 2
)2 3
]3 4
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (
ScreensPolicy( 5
)5 6
]6 7
public 

class 
ScreenController !
:" #"
BaseSecurityController$ :
{ 
private 
readonly 
IScreenService '
_screenService( 6
;6 7
private 
const 
string 

ScreenName '
=( )
ScreenNameConstants* =
.= >
Screens> E
;E F
public 
ScreenController 
(  
IScreenService 
screenService (
,( )
IPermissionService 
permissionService 0
,0 1
ILogger 
< 
ScreenController $
>$ %
logger& ,
), -
: 
base 
( 
permissionService $
,$ %
logger& ,
), -
{ 	
_screenService 
= 
screenService *
??+ -
throw. 3
new4 7!
ArgumentNullException8 M
(M N
nameofN T
(T U
screenServiceU b
)b c
)c d
;d e
}   	
[&& 	
HttpGet&&	 
]&& 
public'' 
IActionResult'' 
Screens'' $
(''$ %
)''% &
{(( 	
Logger)) 
.)) 
LogDebug)) 
()) 
$str)) L
)))L M
;))M N
return** 
View** 
(** 
$str** @
)**@ A
;**A B
}++ 	
[11 	
HttpGet11	 
]11 
[22 	
ResponseCache22	 
(22 
Location22 
=22  !!
ResponseCacheLocation22" 7
.227 8
None228 <
,22< =
NoStore22> E
=22F G
true22H L
)22L M
]22M N
public33 
async33 
Task33 
<33 
IActionResult33 '
>33' (
LoadScreens33) 4
(334 5
)335 6
{44 	
var55 
screens55 
=55 
await55 
_screenService55  .
.55. /
GetAllScreensAsync55/ A
(55A B
)55B C
.55C D
ConfigureAwait55D R
(55R S
false55S X
)55X Y
;55Y Z
var66 
result66 
=66 
screens66  
.66  !
Select66! '
(66' (
s66( )
=>66* ,
new66- 0
{77 
id88 
=88 
s88 
.88 
Id88 
,88 
name99 
=99 
s99 
.99 
Name99 
,99 

created_by:: 
=:: 
s:: 
.:: 
	CreatedBy:: (
,::( )

created_on;; 
=;; 
s;; 
.;; 
	CreatedOn;; (
?;;( )
.;;) *
ToString;;* 2
(;;2 3
$str;;3 H
);;H I
??;;J L
string;;M S
.;;S T
Empty;;T Y
,;;Y Z

updated_by<< 
=<< 
s<< 
.<< 
	UpdatedBy<< (
,<<( )

updated_on== 
=== 
s== 
.== 
	UpdatedOn== (
?==( )
.==) *
ToString==* 2
(==2 3
$str==3 H
)==H I
??==J L
string==M S
.==S T
Empty==T Y
,==Y Z
isActive>> 
=>> 
s>> 
.>> 
IsActive>> %
}?? 
)?? 
.?? 
ToList?? 
(?? 
)?? 
;?? 
LoggerAA 
.AA 
LogDebugAA 
(AA 
$strAA R
,AAR S
resultAAT Z
.AAZ [
CountAA[ `
)AA` a
;AAa b
returnBB 
JsonBB 
(BB 
resultBB 
)BB 
;BB  
}CC 	
[JJ 	
HttpPostJJ	 
]JJ 
publicKK 
asyncKK 
TaskKK 
<KK 
IActionResultKK '
>KK' (

SaveScreenKK) 3
(KK3 4
[KK4 5
FromBodyKK5 =
]KK= >
ScreenRequestDtoKK? O
requestKKP W
)KKW X
{LL 	
ifMM 
(MM 
!MM 

ModelStateMM 
.MM 
IsValidMM #
)MM# $
{NN 
returnOO 
JsonOO 
(OO 
newOO 
{OO  !
successOO" )
=OO* +
falseOO, 1
,OO1 2
messageOO3 :
=OO; <%
InvalidRequestDataMessageOO= V
}OOW X
)OOX Y
;OOY Z
}PP 
ifRR 
(RR 
requestRR 
==RR 
nullRR 
)RR  
{SS 
returnTT 
JsonTT 
(TT 
newTT 
{TT  !
successTT" )
=TT* +
falseTT, 1
,TT1 2
messageTT3 :
=TT; <%
InvalidRequestDataMessageTT= V
}TTW X
)TTX Y
;TTY Z
}UU 
varWW 
currentRoleIdWW 
=WW  
GetCurrentUserRoleIdWW  4
(WW4 5
)WW5 6
;WW6 7
varXX 
permissionErrorXX 
=XX  !
requestXX" )
.XX) *
IdXX* ,
==XX- /
$numXX0 1
?YY 
awaitYY #
ValidatePermissionAsyncYY /
(YY/ 0
currentRoleIdYY0 =
,YY= >

ScreenNameYY? I
,YYI J
$strYYK W
,YYW X
requiresCreateYYY g
:YYg h
trueYYi m
)YYm n
.YYn o
ConfigureAwaitYYo }
(YY} ~
false	YY~ É
)
YYÉ Ñ
:ZZ 
awaitZZ #
ValidatePermissionAsyncZZ /
(ZZ/ 0
currentRoleIdZZ0 =
,ZZ= >

ScreenNameZZ? I
,ZZI J
$strZZK W
,ZZW X
requiresUpdateZZY g
:ZZg h
trueZZi m
)ZZm n
.ZZn o
ConfigureAwaitZZo }
(ZZ} ~
false	ZZ~ É
)
ZZÉ Ñ
;
ZZÑ Ö
if[[ 
([[ 
permissionError[[ 
!=[[  "
null[[# '
)[[' (
{\\ 
return]] 
permissionError]] &
;]]& '
}^^ 
var`` 
userName`` 
=`` 
GetCurrentUserName`` -
(``- .
)``. /
;``/ 0
varaa 
resultaa 
=aa 
awaitaa 
_screenServiceaa -
.aa- .
SaveScreenAsyncaa. =
(aa= >
requestaa> E
,aaE F
userNameaaG O
)aaO P
.aaP Q
ConfigureAwaitaaQ _
(aa_ `
falseaa` e
)aae f
;aaf g
returnbb 
Jsonbb 
(bb 
newbb 
{bb 
successbb %
=bb& '
resultbb( .
.bb. /
Successbb/ 6
,bb6 7
messagebb8 ?
=bb@ A
resultbbB H
.bbH I
MessagebbI P
}bbQ R
)bbR S
;bbS T
}cc 	
[jj 	
HttpPostjj	 
]jj 
publickk 
asynckk 
Taskkk 
<kk 
IActionResultkk '
>kk' (
DeleteScreenkk) 5
(kk5 6
[kk6 7
FromBodykk7 ?
]kk? @
DeleteScreenRequestkkA T
requestkkU \
)kk\ ]
{ll 	
ifmm 
(mm 
!mm 

ModelStatemm 
.mm 
IsValidmm #
)mm# $
{nn 
returnoo 
Jsonoo 
(oo 
newoo 
{oo  !
successoo" )
=oo* +
falseoo, 1
,oo1 2
messageoo3 :
=oo; <%
InvalidRequestDataMessageoo= V
}ooW X
)ooX Y
;ooY Z
}pp 
ifrr 
(rr 
requestrr 
==rr 
nullrr 
||rr  "
requestrr# *
.rr* +
Idrr+ -
<=rr. 0
$numrr1 2
)rr2 3
{ss 
returntt 
Jsontt 
(tt 
newtt 
{tt  !
successtt" )
=tt* +
falsett, 1
,tt1 2
messagett3 :
=tt; <%
InvalidRequestDataMessagett= V
}ttW X
)ttX Y
;ttY Z
}uu 
varww 
currentRoleIdww 
=ww  
GetCurrentUserRoleIdww  4
(ww4 5
)ww5 6
;ww6 7
varxx 
permissionErrorxx 
=xx  !
awaitxx" '#
ValidatePermissionAsyncxx( ?
(xx? @
currentRoleIdxx@ M
,xxM N

ScreenNamexxO Y
,xxY Z
$strxx[ i
,xxi j
requiresDeletexxk y
:xxy z
truexx{ 
)	xx Ä
.yy 
ConfigureAwaityy 
(yy  
falseyy  %
)yy% &
;yy& '
ifzz 
(zz 
permissionErrorzz 
!=zz  "
nullzz# '
)zz' (
{{{ 
return|| 
permissionError|| &
;||& '
}}} 
var 
userName 
= 
GetCurrentUserName -
(- .
). /
;/ 0
var
ÄÄ 
result
ÄÄ 
=
ÄÄ 
await
ÄÄ 
_screenService
ÄÄ -
.
ÄÄ- .
DeleteScreenAsync
ÄÄ. ?
(
ÄÄ? @
request
ÄÄ@ G
.
ÄÄG H
Id
ÄÄH J
,
ÄÄJ K
userName
ÄÄL T
)
ÄÄT U
.
ÄÄU V
ConfigureAwait
ÄÄV d
(
ÄÄd e
false
ÄÄe j
)
ÄÄj k
;
ÄÄk l
return
ÅÅ 
Json
ÅÅ 
(
ÅÅ 
new
ÅÅ 
{
ÅÅ 
success
ÅÅ %
=
ÅÅ& '
result
ÅÅ( .
.
ÅÅ. /
Success
ÅÅ/ 6
,
ÅÅ6 7
message
ÅÅ8 ?
=
ÅÅ@ A
result
ÅÅB H
.
ÅÅH I
Message
ÅÅI P
}
ÅÅQ R
)
ÅÅR S
;
ÅÅS T
}
ÇÇ 	
[
ââ 	
HttpPost
ââ	 
]
ââ 
public
ää 
async
ää 
Task
ää 
<
ää 
IActionResult
ää '
>
ää' (
ActivateScreen
ää) 7
(
ää7 8
[
ää8 9
FromBody
ää9 A
]
ääA B#
ActivateScreenRequest
ääC X
request
ääY `
)
ää` a
{
ãã 	
if
åå 
(
åå 
!
åå 

ModelState
åå 
.
åå 
IsValid
åå #
)
åå# $
{
çç 
return
éé 
Json
éé 
(
éé 
new
éé 
{
éé  !
success
éé" )
=
éé* +
false
éé, 1
,
éé1 2
message
éé3 :
=
éé; <'
InvalidRequestDataMessage
éé= V
}
ééW X
)
ééX Y
;
ééY Z
}
èè 
if
ëë 
(
ëë 
request
ëë 
==
ëë 
null
ëë 
||
ëë  "
request
ëë# *
.
ëë* +
Id
ëë+ -
<=
ëë. 0
$num
ëë1 2
)
ëë2 3
{
íí 
return
ìì 
Json
ìì 
(
ìì 
new
ìì 
{
ìì  !
success
ìì" )
=
ìì* +
false
ìì, 1
,
ìì1 2
message
ìì3 :
=
ìì; <'
InvalidRequestDataMessage
ìì= V
}
ììW X
)
ììX Y
;
ììY Z
}
îî 
var
ññ 
currentRoleId
ññ 
=
ññ "
GetCurrentUserRoleId
ññ  4
(
ññ4 5
)
ññ5 6
;
ññ6 7
var
óó 
permissionError
óó 
=
óó  !
await
óó" '%
ValidatePermissionAsync
óó( ?
(
óó? @
currentRoleId
óó@ M
,
óóM N

ScreenName
óóO Y
,
óóY Z
$str
óó[ k
,
óók l
requiresUpdate
óóm {
:
óó{ |
trueóó} Å
)óóÅ Ç
.
òò 
ConfigureAwait
òò 
(
òò  
false
òò  %
)
òò% &
;
òò& '
if
ôô 
(
ôô 
permissionError
ôô 
!=
ôô  "
null
ôô# '
)
ôô' (
{
öö 
return
õõ 
permissionError
õõ &
;
õõ& '
}
úú 
var
ûû 
userName
ûû 
=
ûû  
GetCurrentUserName
ûû -
(
ûû- .
)
ûû. /
;
ûû/ 0
var
üü 
result
üü 
=
üü 
await
üü 
_screenService
üü -
.
üü- .!
ActivateScreenAsync
üü. A
(
üüA B
request
üüB I
.
üüI J
Id
üüJ L
,
üüL M
userName
üüN V
)
üüV W
.
üüW X
ConfigureAwait
üüX f
(
üüf g
false
üüg l
)
üül m
;
üüm n
return
†† 
Json
†† 
(
†† 
new
†† 
{
†† 
success
†† %
=
††& '
result
††( .
.
††. /
Success
††/ 6
,
††6 7
message
††8 ?
=
††@ A
result
††B H
.
††H I
Message
††I P
}
††Q R
)
††R S
;
††S T
}
°° 	
}
¢¢ 
}££ ﬂï
dD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Controllers\Security\RoleScreenController.cs
	namespace 	!
ThresholdOptimization
 
.  
Controllers  +
.+ ,
Security, 4
{ 
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (

BasePolicy( 2
)2 3
]3 4
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (
RoleAccessPolicy( 8
)8 9
]9 :
public 

class  
RoleScreenController %
:& '"
BaseSecurityController( >
{ 
private 
readonly 
IRoleRepository (
_roleRepository) 8
;8 9
private 
readonly 
IScreenRepository *
_screenRepository+ <
;< =
private 
readonly 
IRoleScreenService +
_roleScreenService, >
;> ?
private 
const 
string 

ScreenName '
=( )
ScreenNameConstants* =
.= >

RoleAccess> H
;H I
private 
const 
string 
RoleIdPropertyName /
=0 1
$str2 :
;: ;
private 
const 
string  
RoleNamePropertyName 1
=2 3
$str4 >
;> ?
public$$  
RoleScreenController$$ #
($$# $
IRoleRepository%% 
roleRepository%% *
,%%* +
IScreenRepository&& 
screenRepository&& .
,&&. /
IRoleScreenService'' 
roleScreenService'' 0
,''0 1
IPermissionService(( 
permissionService(( 0
,((0 1
ILogger)) 
<))  
RoleScreenController)) (
>))( )
logger))* 0
)))0 1
:** 
base** 
(** 
permissionService** $
,**$ %
logger**& ,
)**, -
{++ 	
_roleRepository,, 
=,, 
roleRepository,, ,
??,,- /
throw,,0 5
new,,6 9!
ArgumentNullException,,: O
(,,O P
nameof,,P V
(,,V W
roleRepository,,W e
),,e f
),,f g
;,,g h
_screenRepository-- 
=-- 
screenRepository--  0
??--1 3
throw--4 9
new--: =!
ArgumentNullException--> S
(--S T
nameof--T Z
(--Z [
screenRepository--[ k
)--k l
)--l m
;--m n
_roleScreenService.. 
=..  
roleScreenService..! 2
??..3 5
throw..6 ;
new..< ?!
ArgumentNullException..@ U
(..U V
nameof..V \
(..\ ]
roleScreenService..] n
)..n o
)..o p
;..p q
}// 	
public55 
async55 
Task55 
<55 
IActionResult55 '
>55' (

RoleAccess55) 3
(553 4
)554 5
{66 	
var77 
roles77 
=77 
await77 
_roleRepository77 -
.77- .
GetActiveRolesAsync77. A
(77A B
)77B C
.77C D
ConfigureAwait77D R
(77R S
false77S X
)77X Y
;77Y Z
var88 
screens88 
=88 
await88 
_screenRepository88  1
.881 2!
GetActiveScreensAsync882 G
(88G H
)88H I
.88I J
ConfigureAwait88J X
(88X Y
false88Y ^
)88^ _
;88_ `
var99 !
roleScreenAssignments99 %
=99& '
await99( -
_roleScreenService99. @
.99@ A,
 GetAllRoleScreenAssignmentsAsync99A a
(99a b
)99b c
.99c d
ConfigureAwait99d r
(99r s
false99s x
)99x y
;99y z
ViewBag;; 
.;; 
RoleData;; 
=;; 
new;; "

SelectList;;# -
(;;- .
roles;;. 3
,;;3 4
RoleIdPropertyName;;5 G
,;;G H 
RoleNamePropertyName;;I ]
);;] ^
;;;^ _
ViewBag<< 
.<< 

ScreenData<< 
=<<  
new<<! $

SelectList<<% /
(<</ 0
screens<<0 7
,<<7 8
$str<<9 C
,<<C D
$str<<E Q
)<<Q R
;<<R S
ViewBag== 
.== 
Roles== 
=== 
roles== !
.==! "
ToList==" (
(==( )
)==) *
;==* +
ViewBag>> 
.>> 
Screens>> 
=>> 
screens>> %
.>>% &
Select>>& ,
(>>, -
s>>- .
=>>>/ 1
s>>2 3
.>>3 4

ScreenName>>4 >
)>>> ?
.>>? @
ToList>>@ F
(>>F G
)>>G H
;>>H I
ViewBag?? 
.?? 
RoleScreens?? 
=??  !!
roleScreenAssignments??" 7
;??7 8
awaitBB &
SetViewBagPermissionsAsyncBB ,
(BB, -

ScreenNameBB- 7
)BB7 8
;BB8 9
returnDD 
ViewDD 
(DD 
$strDD G
)DDG H
;DDH I
}EE 	
[KK 	
HttpGetKK	 
]KK 
[LL 	
ResponseCacheLL	 
(LL 
LocationLL 
=LL  !!
ResponseCacheLocationLL" 7
.LL7 8
NoneLL8 <
,LL< =
NoStoreLL> E
=LLF G
trueLLH L
)LLL M
]LLM N
publicMM 
asyncMM 
TaskMM 
<MM 
IActionResultMM '
>MM' (&
LoadRoleAccessDropdownDataMM) C
(MMC D
)MMD E
{NN 	
varQQ 
rolesQQ 
=QQ 
awaitQQ 
_roleRepositoryQQ -
.QQ- .
GetAllAsyncQQ. 9
(QQ9 :
)QQ: ;
.QQ; <
ConfigureAwaitQQ< J
(QQJ K
falseQQK P
)QQP Q
;QQQ R
varRR 
screensRR 
=RR 
awaitRR 
_screenRepositoryRR  1
.RR1 2
GetAllAsyncRR2 =
(RR= >
)RR> ?
.RR? @
ConfigureAwaitRR@ N
(RRN O
falseRRO T
)RRT U
;RRU V
varTT 
	roleItemsTT 
=TT 
rolesTT !
.TT! "
SelectTT" (
(TT( )
rTT) *
=>TT+ -
newTT. 1
{UU 
idVV 
=VV 
rVV 
.VV 
RoleIdVV 
,VV 
nameWW 
=WW 
rWW 
.WW 
RoleNameWW !
,WW! "
isActiveXX 
=XX 
!XX 
rXX 
.XX 
	IsDeletedXX '
}YY 
)YY 
.YY 
ToListYY 
(YY 
)YY 
;YY 
var[[ 
screenItems[[ 
=[[ 
screens[[ %
.[[% &
Select[[& ,
([[, -
s[[- .
=>[[/ 1
new[[2 5
{\\ 
id]] 
=]] 
s]] 
.]] 
ScreenId]] 
,]]  
name^^ 
=^^ 
s^^ 
.^^ 

ScreenName^^ #
,^^# $
isActive__ 
=__ 
!__ 
s__ 
.__ 
	IsDeleted__ '
}`` 
)`` 
.`` 
ToList`` 
(`` 
)`` 
;`` 
returnbb 
Jsonbb 
(bb 
newbb 
{cc 
rolesdd 
=dd 
	roleItemsdd !
,dd! "
screensee 
=ee 
screenItemsee %
}ff 
)ff 
;ff 
}gg 	
[nn 	
HttpPostnn	 
]nn 
[oo 	
SuppressMessageoo	 
(oo 
$stroo #
,oo# $
$stroo% g
,oog h
Justificationooi v
=oow x
$str	ooy “
)
oo“ ”
]
oo” ‘
publicpp 
asyncpp 
Taskpp 
<pp 
IActionResultpp '
>pp' (
SaveRoleScreenspp) 8
(pp8 9
[pp9 :
FromBodypp: B
]ppB C%
SaveRoleScreensRequestDtoppD ]
requestpp^ e
)ppe f
{qq 	
varrr 
validationErrorrr 
=rr  !
ValidateModelStaterr" 4
(rr4 5
)rr5 6
;rr6 7
ifss 
(ss 
validationErrorss 
!=ss  "
nullss# '
)ss' (
{tt 
returnuu 
validationErroruu &
;uu& '
}vv 
ifxx 
(xx 
requestxx 
==xx 
nullxx 
||xx  "
requestxx# *
.xx* +
RoleIdxx+ 1
<=xx2 4
$numxx5 6
)xx6 7
{yy 
returnzz 
Jsonzz 
(zz 
newzz 
{zz  !
successzz" )
=zz* +
falsezz, 1
,zz1 2
messagezz3 :
=zz; <%
InvalidRequestDataMessagezz= V
,zzV W
	errorCodezzX a
=zzb c
$strzzd v
}zzw x
)zzx y
;zzy z
}{{ 
var~~ 
currentRoleId~~ 
=~~  
GetCurrentUserRoleId~~  4
(~~4 5
)~~5 6
;~~6 7
var 
permissionError 
=  !
await" '#
ValidatePermissionAsync( ?
(? @
currentRoleId@ M
,M N

ScreenNameO Y
,Y Z
$str[ l
,l m
requiresCreaten |
:| }
true	~ Ç
,
Ç É
requiresUpdate
Ñ í
:
í ì
true
î ò
)
ò ô
;
ô ö
if
ÄÄ 
(
ÄÄ 
permissionError
ÄÄ 
!=
ÄÄ  "
null
ÄÄ# '
)
ÄÄ' (
{
ÅÅ 
return
ÇÇ 
permissionError
ÇÇ &
;
ÇÇ& '
}
ÉÉ 
var
ÖÖ 
userName
ÖÖ 
=
ÖÖ  
GetCurrentUserName
ÖÖ -
(
ÖÖ- .
)
ÖÖ. /
;
ÖÖ/ 0
var
ÜÜ 
currentRoleName
ÜÜ 
=
ÜÜ  !$
GetCurrentUserRoleName
ÜÜ" 8
(
ÜÜ8 9
)
ÜÜ9 :
;
ÜÜ: ;
var
áá 
role
áá 
=
áá 
await
áá 
_roleRepository
áá ,
.
áá, -
GetByIdAsync
áá- 9
(
áá9 :
request
áá: A
.
ááA B
RoleId
ááB H
)
ááH I
.
ááI J
ConfigureAwait
ááJ X
(
ááX Y
false
ááY ^
)
áá^ _
;
áá_ `
var
àà 
roleName
àà 
=
àà 
role
àà 
?
àà  
.
àà  !
RoleName
àà! )
??
àà* ,
UnknownRoleName
àà- <
;
àà< =
var
ää 
result
ää 
=
ää 
await
ää  
_roleScreenService
ää 1
.
ää1 2"
SaveRoleScreensAsync
ää2 F
(
ääF G
request
ääG N
,
ääN O
userName
ääP X
)
ääX Y
.
ääY Z
ConfigureAwait
ääZ h
(
ääh i
false
ääi n
)
ään o
;
ääo p
if
çç 
(
çç 
result
çç 
.
çç 
Success
çç 
)
çç 
{
éé 
Logger
èè 
.
èè 
LogInformation
èè %
(
èè% &
$strèè& ä
,èèä ã
userName
êê 
,
êê 
currentRoleName
êê -
,
êê- .
roleName
êê/ 7
,
êê7 8
request
êê9 @
.
êê@ A
RoleId
êêA G
)
êêG H
;
êêH I
}
ëë 
return
ìì 
Json
ìì 
(
ìì 
new
ìì 
{
ìì 
success
ìì %
=
ìì& '
result
ìì( .
.
ìì. /
Success
ìì/ 6
,
ìì6 7
message
ìì8 ?
=
ìì@ A
result
ììB H
.
ììH I
Message
ììI P
}
ììQ R
)
ììR S
;
ììS T
}
îî 	
[
öö 	
HttpGet
öö	 
]
öö 
[
õõ 	
ResponseCache
õõ	 
(
õõ 
Location
õõ 
=
õõ  !#
ResponseCacheLocation
õõ" 7
.
õõ7 8
None
õõ8 <
,
õõ< =
NoStore
õõ> E
=
õõF G
true
õõH L
)
õõL M
]
õõM N
public
úú 
async
úú 
Task
úú 
<
úú 
IActionResult
úú '
>
úú' (
LoadRoleAccess
úú) 7
(
úú7 8
)
úú8 9
{
ùù 	
var
ûû 
permissions
ûû 
=
ûû 
await
ûû # 
_roleScreenService
ûû$ 6
.
ûû6 7$
GetAllPermissionsAsync
ûû7 M
(
ûûM N
)
ûûN O
.
ûûO P
ConfigureAwait
ûûP ^
(
ûû^ _
false
ûû_ d
)
ûûd e
;
ûûe f
var
üü 
result
üü 
=
üü 
permissions
üü $
.
üü$ %
Select
üü% +
(
üü+ ,
p
üü, -
=>
üü. 0
new
üü1 4
{
†† 
roleId
°° 
=
°° 
p
°° 
.
°° 
RoleId
°° !
,
°°! "
roleName
¢¢ 
=
¢¢ 
p
¢¢ 
.
¢¢ 
RoleName
¢¢ %
,
¢¢% &
screenId
££ 
=
££ 
p
££ 
.
££ 
ScreenId
££ %
,
££% &

screenName
§§ 
=
§§ 
p
§§ 
.
§§ 

ScreenName
§§ )
,
§§) *
canView
•• 
=
•• 
p
•• 
.
•• 
CanView
•• #
,
••# $
	canCreate
¶¶ 
=
¶¶ 
p
¶¶ 
.
¶¶ 
	CanCreate
¶¶ '
,
¶¶' (
	canUpdate
ßß 
=
ßß 
p
ßß 
.
ßß 
	CanUpdate
ßß '
,
ßß' (
	canDelete
®® 
=
®® 
p
®® 
.
®® 
	CanDelete
®® '
,
®®' (
isActive
©© 
=
©© 
p
©© 
.
©© 
IsActive
©© %
}
™™ 
)
™™ 
.
™™ 
ToList
™™ 
(
™™ 
)
™™ 
;
™™ 
return
¨¨ 
Json
¨¨ 
(
¨¨ 
result
¨¨ 
)
¨¨ 
;
¨¨  
}
≠≠ 	
[
¥¥ 	
HttpPost
¥¥	 
]
¥¥ 
[
µµ 	
SuppressMessage
µµ	 
(
µµ 
$str
µµ #
,
µµ# $
$str
µµ% g
,
µµg h
Justification
µµi v
=
µµw x
$strµµy “
)µµ“ ”
]µµ” ‘
public
∂∂ 
async
∂∂ 
Task
∂∂ 
<
∂∂ 
IActionResult
∂∂ '
>
∂∂' (
SavePermission
∂∂) 7
(
∂∂7 8
[
∂∂8 9
FromBody
∂∂9 A
]
∂∂A B&
SavePermissionRequestDto
∂∂C [
request
∂∂\ c
)
∂∂c d
{
∑∑ 	
var
∏∏ 
validationError
∏∏ 
=
∏∏  ! 
ValidateModelState
∏∏" 4
(
∏∏4 5
)
∏∏5 6
;
∏∏6 7
if
ππ 
(
ππ 
validationError
ππ 
!=
ππ  "
null
ππ# '
)
ππ' (
{
∫∫ 
return
ªª 
validationError
ªª &
;
ªª& '
}
ºº 
if
ææ 
(
ææ 
request
ææ 
==
ææ 
null
ææ 
||
ææ  "
request
ææ# *
.
ææ* +
RoleId
ææ+ 1
<=
ææ2 4
$num
ææ5 6
||
ææ7 9
request
ææ: A
.
ææA B
ScreenId
ææB J
<=
ææK M
$num
ææN O
)
ææO P
{
øø 
return
¿¿ 
Json
¿¿ 
(
¿¿ 
new
¿¿ 
{
¿¿  !
success
¿¿" )
=
¿¿* +
false
¿¿, 1
,
¿¿1 2
message
¿¿3 :
=
¿¿; <'
InvalidRequestDataMessage
¿¿= V
,
¿¿V W
	errorCode
¿¿X a
=
¿¿b c
$str
¿¿d v
}
¿¿w x
)
¿¿x y
;
¿¿y z
}
¡¡ 
var
ƒƒ 
currentRoleId
ƒƒ 
=
ƒƒ "
GetCurrentUserRoleId
ƒƒ  4
(
ƒƒ4 5
)
ƒƒ5 6
;
ƒƒ6 7
var
≈≈ 
permissionError
≈≈ 
=
≈≈  !
await
≈≈" '%
ValidatePermissionAsync
≈≈( ?
(
≈≈? @
currentRoleId
≈≈@ M
,
≈≈M N

ScreenName
≈≈O Y
,
≈≈Y Z
$str
≈≈[ k
,
≈≈k l
requiresCreate
≈≈m {
:
≈≈{ |
true≈≈} Å
,≈≈Å Ç
requiresUpdate≈≈É ë
:≈≈ë í
true≈≈ì ó
)≈≈ó ò
;≈≈ò ô
if
∆∆ 
(
∆∆ 
permissionError
∆∆ 
!=
∆∆  "
null
∆∆# '
)
∆∆' (
{
«« 
return
»» 
permissionError
»» &
;
»»& '
}
…… 
var
ÀÀ 
userName
ÀÀ 
=
ÀÀ  
GetCurrentUserName
ÀÀ -
(
ÀÀ- .
)
ÀÀ. /
;
ÀÀ/ 0
var
ÃÃ 
currentRoleName
ÃÃ 
=
ÃÃ  !$
GetCurrentUserRoleName
ÃÃ" 8
(
ÃÃ8 9
)
ÃÃ9 :
;
ÃÃ: ;
var
ÕÕ 
role
ÕÕ 
=
ÕÕ 
await
ÕÕ 
_roleRepository
ÕÕ ,
.
ÕÕ, -
GetByIdAsync
ÕÕ- 9
(
ÕÕ9 :
request
ÕÕ: A
.
ÕÕA B
RoleId
ÕÕB H
)
ÕÕH I
.
ÕÕI J
ConfigureAwait
ÕÕJ X
(
ÕÕX Y
false
ÕÕY ^
)
ÕÕ^ _
;
ÕÕ_ `
var
ŒŒ 
screen
ŒŒ 
=
ŒŒ 
await
ŒŒ 
_screenRepository
ŒŒ 0
.
ŒŒ0 1
GetByIdAsync
ŒŒ1 =
(
ŒŒ= >
request
ŒŒ> E
.
ŒŒE F
ScreenId
ŒŒF N
)
ŒŒN O
.
ŒŒO P
ConfigureAwait
ŒŒP ^
(
ŒŒ^ _
false
ŒŒ_ d
)
ŒŒd e
;
ŒŒe f
var
œœ 
roleName
œœ 
=
œœ 
role
œœ 
?
œœ  
.
œœ  !
RoleName
œœ! )
??
œœ* ,
UnknownRoleName
œœ- <
;
œœ< =
var
–– 

screenName
–– 
=
–– 
screen
–– #
?
––# $
.
––$ %

ScreenName
––% /
??
––0 2
UnknownRoleName
––3 B
;
––B C
var
““ 
result
““ 
=
““ 
await
““  
_roleScreenService
““ 1
.
““1 2!
SavePermissionAsync
““2 E
(
““E F
request
““F M
,
““M N
userName
““O W
)
““W X
.
““X Y
ConfigureAwait
““Y g
(
““g h
false
““h m
)
““m n
;
““n o
if
’’ 
(
’’ 
result
’’ 
.
’’ 
Success
’’ 
)
’’ 
{
÷÷ 
Logger
◊◊ 
.
◊◊ 
LogInformation
◊◊ %
(
◊◊% &
$str◊◊& î
,◊◊î ï
userName
ÿÿ 
,
ÿÿ 
currentRoleName
ÿÿ -
,
ÿÿ- .
roleName
ÿÿ/ 7
,
ÿÿ7 8

screenName
ÿÿ9 C
)
ÿÿC D
;
ÿÿD E
}
ŸŸ 
return
€€ 
Json
€€ 
(
€€ 
new
€€ 
{
€€ 
success
€€ %
=
€€& '
result
€€( .
.
€€. /
Success
€€/ 6
,
€€6 7
message
€€8 ?
=
€€@ A
result
€€B H
.
€€H I
Message
€€I P
}
€€Q R
)
€€R S
;
€€S T
}
‹‹ 	
[
„„ 	
HttpPost
„„	 
]
„„ 
[
‰‰ 	
SuppressMessage
‰‰	 
(
‰‰ 
$str
‰‰ #
,
‰‰# $
$str
‰‰% g
,
‰‰g h
Justification
‰‰i v
=
‰‰w x
$str‰‰y “
)‰‰“ ”
]‰‰” ‘
public
ÂÂ 
async
ÂÂ 
Task
ÂÂ 
<
ÂÂ 
IActionResult
ÂÂ '
>
ÂÂ' (
DeletePermission
ÂÂ) 9
(
ÂÂ9 :
[
ÂÂ: ;
FromBody
ÂÂ; C
]
ÂÂC D%
DeletePermissionRequest
ÂÂE \
request
ÂÂ] d
)
ÂÂd e
{
ÊÊ 	
var
ÁÁ 
validationError
ÁÁ 
=
ÁÁ  ! 
ValidateModelState
ÁÁ" 4
(
ÁÁ4 5
)
ÁÁ5 6
;
ÁÁ6 7
if
ËË 
(
ËË 
validationError
ËË 
!=
ËË  "
null
ËË# '
)
ËË' (
{
ÈÈ 
return
ÍÍ 
validationError
ÍÍ &
;
ÍÍ& '
}
ÎÎ 
if
ÌÌ 
(
ÌÌ 
request
ÌÌ 
==
ÌÌ 
null
ÌÌ 
||
ÌÌ  "
request
ÌÌ# *
.
ÌÌ* +
RoleId
ÌÌ+ 1
<=
ÌÌ2 4
$num
ÌÌ5 6
||
ÌÌ7 9
request
ÌÌ: A
.
ÌÌA B
ScreenId
ÌÌB J
<=
ÌÌK M
$num
ÌÌN O
)
ÌÌO P
{
ÓÓ 
return
ÔÔ 
Json
ÔÔ 
(
ÔÔ 
new
ÔÔ 
{
ÔÔ  !
success
ÔÔ" )
=
ÔÔ* +
false
ÔÔ, 1
,
ÔÔ1 2
message
ÔÔ3 :
=
ÔÔ; <'
InvalidRequestDataMessage
ÔÔ= V
,
ÔÔV W
	errorCode
ÔÔX a
=
ÔÔb c
$str
ÔÔd v
}
ÔÔw x
)
ÔÔx y
;
ÔÔy z
}
 
var
ÛÛ 
currentRoleId
ÛÛ 
=
ÛÛ "
GetCurrentUserRoleId
ÛÛ  4
(
ÛÛ4 5
)
ÛÛ5 6
;
ÛÛ6 7
var
ÙÙ 
permissionError
ÙÙ 
=
ÙÙ  !
await
ÙÙ" '%
ValidatePermissionAsync
ÙÙ( ?
(
ÙÙ? @
currentRoleId
ÙÙ@ M
,
ÙÙM N

ScreenName
ÙÙO Y
,
ÙÙY Z
$str
ÙÙ[ m
,
ÙÙm n
requiresDelete
ÙÙo }
:
ÙÙ} ~
trueÙÙ É
)ÙÙÉ Ñ
;ÙÙÑ Ö
if
ıı 
(
ıı 
permissionError
ıı 
!=
ıı  "
null
ıı# '
)
ıı' (
{
ˆˆ 
return
˜˜ 
permissionError
˜˜ &
;
˜˜& '
}
¯¯ 
var
˙˙ 
userName
˙˙ 
=
˙˙  
GetCurrentUserName
˙˙ -
(
˙˙- .
)
˙˙. /
;
˙˙/ 0
var
˚˚ 
currentRoleName
˚˚ 
=
˚˚  !$
GetCurrentUserRoleName
˚˚" 8
(
˚˚8 9
)
˚˚9 :
;
˚˚: ;
var
¸¸ 
role
¸¸ 
=
¸¸ 
await
¸¸ 
_roleRepository
¸¸ ,
.
¸¸, -
GetByIdAsync
¸¸- 9
(
¸¸9 :
request
¸¸: A
.
¸¸A B
RoleId
¸¸B H
)
¸¸H I
.
¸¸I J
ConfigureAwait
¸¸J X
(
¸¸X Y
false
¸¸Y ^
)
¸¸^ _
;
¸¸_ `
var
˝˝ 
screen
˝˝ 
=
˝˝ 
await
˝˝ 
_screenRepository
˝˝ 0
.
˝˝0 1
GetByIdAsync
˝˝1 =
(
˝˝= >
request
˝˝> E
.
˝˝E F
ScreenId
˝˝F N
)
˝˝N O
.
˝˝O P
ConfigureAwait
˝˝P ^
(
˝˝^ _
false
˝˝_ d
)
˝˝d e
;
˝˝e f
var
˛˛ 
roleName
˛˛ 
=
˛˛ 
role
˛˛ 
?
˛˛  
.
˛˛  !
RoleName
˛˛! )
??
˛˛* ,
UnknownRoleName
˛˛- <
;
˛˛< =
var
ˇˇ 

screenName
ˇˇ 
=
ˇˇ 
screen
ˇˇ #
?
ˇˇ# $
.
ˇˇ$ %

ScreenName
ˇˇ% /
??
ˇˇ0 2
UnknownRoleName
ˇˇ3 B
;
ˇˇB C
var
ÅÅ 
result
ÅÅ 
=
ÅÅ 
await
ÅÅ  
_roleScreenService
ÅÅ 1
.
ÅÅ1 2#
DeletePermissionAsync
ÅÅ2 G
(
ÅÅG H
request
ÅÅH O
.
ÅÅO P
RoleId
ÅÅP V
,
ÅÅV W
request
ÅÅX _
.
ÅÅ_ `
ScreenId
ÅÅ` h
,
ÅÅh i
userName
ÅÅj r
)
ÅÅr s
.
ÅÅs t
ConfigureAwaitÅÅt Ç
(ÅÅÇ É
falseÅÅÉ à
)ÅÅà â
;ÅÅâ ä
if
ÑÑ 
(
ÑÑ 
result
ÑÑ 
.
ÑÑ 
Success
ÑÑ 
)
ÑÑ 
{
ÖÖ 
Logger
ÜÜ 
.
ÜÜ 
LogInformation
ÜÜ %
(
ÜÜ% &
$strÜÜ& ñ
,ÜÜñ ó
userName
áá 
,
áá 
currentRoleName
áá -
,
áá- .
roleName
áá/ 7
,
áá7 8

screenName
áá9 C
)
ááC D
;
ááD E
}
àà 
return
ää 
Json
ää 
(
ää 
new
ää 
{
ää 
success
ää %
=
ää& '
result
ää( .
.
ää. /
Success
ää/ 6
,
ää6 7
message
ää8 ?
=
ää@ A
result
ääB H
.
ääH I
Message
ääI P
}
ääQ R
)
ääR S
;
ääS T
}
ãã 	
[
íí 	
HttpPost
íí	 
]
íí 
[
ìì 	
SuppressMessage
ìì	 
(
ìì 
$str
ìì #
,
ìì# $
$str
ìì% g
,
ììg h
Justification
ììi v
=
ììw x
$strììy “
)ìì“ ”
]ìì” ‘
public
îî 
async
îî 
Task
îî 
<
îî 
IActionResult
îî '
>
îî' ( 
ActivatePermission
îî) ;
(
îî; <
[
îî< =
FromBody
îî= E
]
îîE F'
ActivatePermissionRequest
îîG `
request
îîa h
)
îîh i
{
ïï 	
var
ññ 
validationError
ññ 
=
ññ  ! 
ValidateModelState
ññ" 4
(
ññ4 5
)
ññ5 6
;
ññ6 7
if
óó 
(
óó 
validationError
óó 
!=
óó  "
null
óó# '
)
óó' (
{
òò 
return
ôô 
validationError
ôô &
;
ôô& '
}
öö 
if
úú 
(
úú 
request
úú 
==
úú 
null
úú 
||
úú  "
request
úú# *
.
úú* +
RoleId
úú+ 1
<=
úú2 4
$num
úú5 6
||
úú7 9
request
úú: A
.
úúA B
ScreenId
úúB J
<=
úúK M
$num
úúN O
)
úúO P
{
ùù 
return
ûû 
Json
ûû 
(
ûû 
new
ûû 
{
ûû  !
success
ûû" )
=
ûû* +
false
ûû, 1
,
ûû1 2
message
ûû3 :
=
ûû; <'
InvalidRequestDataMessage
ûû= V
,
ûûV W
	errorCode
ûûX a
=
ûûb c
$str
ûûd v
}
ûûw x
)
ûûx y
;
ûûy z
}
üü 
var
¢¢ 
currentRoleId
¢¢ 
=
¢¢ "
GetCurrentUserRoleId
¢¢  4
(
¢¢4 5
)
¢¢5 6
;
¢¢6 7
var
££ 
permissionError
££ 
=
££  !
await
££" '%
ValidatePermissionAsync
££( ?
(
££? @
currentRoleId
££@ M
,
££M N

ScreenName
££O Y
,
££Y Z
$str
££[ o
,
££o p
requiresUpdate
££q 
:££ Ä
true££Å Ö
)££Ö Ü
;££Ü á
if
§§ 
(
§§ 
permissionError
§§ 
!=
§§  "
null
§§# '
)
§§' (
{
•• 
return
¶¶ 
permissionError
¶¶ &
;
¶¶& '
}
ßß 
var
©© 
userName
©© 
=
©©  
GetCurrentUserName
©© -
(
©©- .
)
©©. /
;
©©/ 0
var
™™ 
currentRoleName
™™ 
=
™™  !$
GetCurrentUserRoleName
™™" 8
(
™™8 9
)
™™9 :
;
™™: ;
var
´´ 
role
´´ 
=
´´ 
await
´´ 
_roleRepository
´´ ,
.
´´, -
GetByIdAsync
´´- 9
(
´´9 :
request
´´: A
.
´´A B
RoleId
´´B H
)
´´H I
.
´´I J
ConfigureAwait
´´J X
(
´´X Y
false
´´Y ^
)
´´^ _
;
´´_ `
var
¨¨ 
screen
¨¨ 
=
¨¨ 
await
¨¨ 
_screenRepository
¨¨ 0
.
¨¨0 1
GetByIdAsync
¨¨1 =
(
¨¨= >
request
¨¨> E
.
¨¨E F
ScreenId
¨¨F N
)
¨¨N O
.
¨¨O P
ConfigureAwait
¨¨P ^
(
¨¨^ _
false
¨¨_ d
)
¨¨d e
;
¨¨e f
var
≠≠ 
roleName
≠≠ 
=
≠≠ 
role
≠≠ 
?
≠≠  
.
≠≠  !
RoleName
≠≠! )
??
≠≠* ,
UnknownRoleName
≠≠- <
;
≠≠< =
var
ÆÆ 

screenName
ÆÆ 
=
ÆÆ 
screen
ÆÆ #
?
ÆÆ# $
.
ÆÆ$ %

ScreenName
ÆÆ% /
??
ÆÆ0 2
UnknownRoleName
ÆÆ3 B
;
ÆÆB C
var
∞∞ 
result
∞∞ 
=
∞∞ 
await
∞∞  
_roleScreenService
∞∞ 1
.
∞∞1 2%
ActivatePermissionAsync
∞∞2 I
(
∞∞I J
request
∞∞J Q
.
∞∞Q R
RoleId
∞∞R X
,
∞∞X Y
request
∞∞Z a
.
∞∞a b
ScreenId
∞∞b j
,
∞∞j k
userName
∞∞l t
)
∞∞t u
.
∞∞u v
ConfigureAwait∞∞v Ñ
(∞∞Ñ Ö
false∞∞Ö ä
)∞∞ä ã
;∞∞ã å
if
≥≥ 
(
≥≥ 
result
≥≥ 
.
≥≥ 
Success
≥≥ 
)
≥≥ 
{
¥¥ 
Logger
µµ 
.
µµ 
LogInformation
µµ %
(
µµ% &
$strµµ& ò
,µµò ô
userName
∂∂ 
,
∂∂ 
currentRoleName
∂∂ -
,
∂∂- .
roleName
∂∂/ 7
,
∂∂7 8

screenName
∂∂9 C
)
∂∂C D
;
∂∂D E
}
∑∑ 
return
ππ 
Json
ππ 
(
ππ 
new
ππ 
{
ππ 
success
ππ %
=
ππ& '
result
ππ( .
.
ππ. /
Success
ππ/ 6
,
ππ6 7
message
ππ8 ?
=
ππ@ A
result
ππB H
.
ππH I
Message
ππI P
}
ππQ R
)
ππR S
;
ππS T
}
∫∫ 	
[
¡¡ 	
HttpPost
¡¡	 
]
¡¡ 
[
¬¬ 	
SuppressMessage
¬¬	 
(
¬¬ 
$str
¬¬ #
,
¬¬# $
$str
¬¬% g
,
¬¬g h
Justification
¬¬i v
=
¬¬w x
$str¬¬y “
)¬¬“ ”
]¬¬” ‘
public
√√ 
async
√√ 
Task
√√ 
<
√√ 
IActionResult
√√ '
>
√√' (
DeleteScreenRoles
√√) :
(
√√: ;
[
√√; <
FromBody
√√< D
]
√√D E&
DeleteScreenRolesRequest
√√F ^
request
√√_ f
)
√√f g
{
ƒƒ 	
var
≈≈ 
validationError
≈≈ 
=
≈≈  ! 
ValidateModelState
≈≈" 4
(
≈≈4 5
)
≈≈5 6
;
≈≈6 7
if
∆∆ 
(
∆∆ 
validationError
∆∆ 
!=
∆∆  "
null
∆∆# '
)
∆∆' (
{
«« 
return
»» 
validationError
»» &
;
»»& '
}
…… 
if
ÀÀ 
(
ÀÀ 
request
ÀÀ 
==
ÀÀ 
null
ÀÀ 
||
ÀÀ  "
request
ÀÀ# *
.
ÀÀ* +
RoleId
ÀÀ+ 1
<=
ÀÀ2 4
$num
ÀÀ5 6
)
ÀÀ6 7
{
ÃÃ 
return
ÕÕ 
Json
ÕÕ 
(
ÕÕ 
new
ÕÕ 
{
ÕÕ  !
success
ÕÕ" )
=
ÕÕ* +
false
ÕÕ, 1
,
ÕÕ1 2
message
ÕÕ3 :
=
ÕÕ; <'
InvalidRequestDataMessage
ÕÕ= V
,
ÕÕV W
	errorCode
ÕÕX a
=
ÕÕb c
$str
ÕÕd v
}
ÕÕw x
)
ÕÕx y
;
ÕÕy z
}
ŒŒ 
var
—— 
currentRoleId
—— 
=
—— "
GetCurrentUserRoleId
——  4
(
——4 5
)
——5 6
;
——6 7
var
““ 
permissionError
““ 
=
““  !
await
““" '%
ValidatePermissionAsync
““( ?
(
““? @
currentRoleId
““@ M
,
““M N

ScreenName
““O Y
,
““Y Z
$str
““[ n
,
““n o
requiresDelete
““p ~
:
““~ 
true““Ä Ñ
)““Ñ Ö
;““Ö Ü
if
”” 
(
”” 
permissionError
”” 
!=
””  "
null
””# '
)
””' (
{
‘‘ 
return
’’ 
permissionError
’’ &
;
’’& '
}
÷÷ 
var
ÿÿ 
userName
ÿÿ 
=
ÿÿ  
GetCurrentUserName
ÿÿ -
(
ÿÿ- .
)
ÿÿ. /
;
ÿÿ/ 0
var
ŸŸ 
currentRoleName
ŸŸ 
=
ŸŸ  !$
GetCurrentUserRoleName
ŸŸ" 8
(
ŸŸ8 9
)
ŸŸ9 :
;
ŸŸ: ;
var
⁄⁄ 
role
⁄⁄ 
=
⁄⁄ 
await
⁄⁄ 
_roleRepository
⁄⁄ ,
.
⁄⁄, -
GetByIdAsync
⁄⁄- 9
(
⁄⁄9 :
request
⁄⁄: A
.
⁄⁄A B
RoleId
⁄⁄B H
)
⁄⁄H I
.
⁄⁄I J
ConfigureAwait
⁄⁄J X
(
⁄⁄X Y
false
⁄⁄Y ^
)
⁄⁄^ _
;
⁄⁄_ `
var
€€ 
roleName
€€ 
=
€€ 
role
€€ 
?
€€  
.
€€  !
RoleName
€€! )
??
€€* ,
UnknownRoleName
€€- <
;
€€< =
var
›› 
result
›› 
=
›› 
await
››  
_roleScreenService
›› 1
.
››1 2$
DeleteRoleScreensAsync
››2 H
(
››H I
request
››I P
.
››P Q
RoleId
››Q W
,
››W X
userName
››Y a
)
››a b
.
››b c
ConfigureAwait
››c q
(
››q r
false
››r w
)
››w x
;
››x y
if
‡‡ 
(
‡‡ 
result
‡‡ 
.
‡‡ 
Success
‡‡ 
)
‡‡ 
{
·· 
Logger
‚‚ 
.
‚‚ 
LogInformation
‚‚ %
(
‚‚% &
$str‚‚& å
,‚‚å ç
userName
„„ 
,
„„ 
currentRoleName
„„ -
,
„„- .
roleName
„„/ 7
,
„„7 8
request
„„9 @
.
„„@ A
RoleId
„„A G
)
„„G H
;
„„H I
}
‰‰ 
return
ÊÊ 
Json
ÊÊ 
(
ÊÊ 
new
ÊÊ 
{
ÊÊ 
success
ÊÊ %
=
ÊÊ& '
result
ÊÊ( .
.
ÊÊ. /
Success
ÊÊ/ 6
,
ÊÊ6 7
message
ÊÊ8 ?
=
ÊÊ@ A
result
ÊÊB H
.
ÊÊH I
Message
ÊÊI P
}
ÊÊQ R
)
ÊÊR S
;
ÊÊS T
}
ÁÁ 	
}
ËË 
}ÈÈ ÿµ
^D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Controllers\Security\RoleController.cs
	namespace

 	!
ThresholdOptimization


 
.

  
Controllers

  +
.

+ ,
Security

, 4
{ 
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (

BasePolicy( 2
)2 3
]3 4
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (
RolesPolicy( 3
)3 4
]4 5
public 

class 
RoleController 
:  !"
BaseSecurityController" 8
{ 
private 
readonly 
IRoleService %
_roleService& 2
;2 3
private 
const 
string 

ScreenName '
=( )
ScreenNameConstants* =
.= >
Roles> C
;C D
public 
RoleController 
( 
IRoleService 
roleService $
,$ %
IPermissionService 
permissionService 0
,0 1
ILogger   
<   
RoleController   "
>  " #
logger  $ *
)  * +
:!! 
base!! 
(!! 
permissionService!! $
,!!$ %
logger!!& ,
)!!, -
{"" 	
_roleService## 
=## 
roleService## &
??##' )
throw##* /
new##0 3!
ArgumentNullException##4 I
(##I J
nameof##J P
(##P Q
roleService##Q \
)##\ ]
)##] ^
;##^ _
}$$ 	
public** 
async** 
Task** 
<** 
IActionResult** '
>**' (
Roles**) .
(**. /
)**/ 0
{++ 	
await,, &
SetViewBagPermissionsAsync,, ,
(,,, -

ScreenName,,- 7
),,7 8
;,,8 9
return-- 
View-- 
(-- 
$str-- <
)--< =
;--= >
}.. 	
[55 	
HttpGet55	 
]55 
[66 	
ResponseCache66	 
(66 
Location66 
=66  !!
ResponseCacheLocation66" 7
.667 8
None668 <
,66< =
NoStore66> E
=66F G
true66H L
)66L M
]66M N
[77 	
SuppressMessage77	 
(77 
$str77 #
,77# $
$str77% g
,77g h
Justification77i v
=77w x
$str	77y “
)
77“ ”
]
77” ‘
public88 
async88 
Task88 
<88 
IActionResult88 '
>88' (#
CheckRoleHasPermissions88) @
(88@ A
int88A D
roleId88E K
)88K L
{99 	
var:: 
validationError:: 
=::  !
ValidateModelState::" 4
(::4 5
)::5 6
;::6 7
if;; 
(;; 
validationError;; 
!=;;  "
null;;# '
);;' (
{<< 
return== 
Json== 
(== 
new== 
{==  !
hasPermissions==" 0
===1 2
false==3 8
,==8 9
	errorCode==: C
===D E
$str==F X
}==Y Z
)==Z [
;==[ \
}>> 
if@@ 
(@@ 
roleId@@ 
<=@@ 
$num@@ 
)@@ 
{AA 
returnBB 
JsonBB 
(BB 
newBB 
{BB  !
hasPermissionsBB" 0
=BB1 2
falseBB3 8
,BB8 9
	errorCodeBB: C
=BBD E
$strBBF X
}BBY Z
)BBZ [
;BB[ \
}CC 
varFF 
hasPermissionsFF 
=FF  
awaitFF! &
PermissionServiceFF' 8
.FF8 9#
RoleHasPermissionsAsyncFF9 P
(FFP Q
roleIdFFQ W
)FFW X
.FFX Y
ConfigureAwaitFFY g
(FFg h
falseFFh m
)FFm n
;FFn o
returnHH 
JsonHH 
(HH 
newHH 
{HH 
hasPermissionsHH ,
=HH- .
hasPermissionsHH/ =
}HH> ?
)HH? @
;HH@ A
}II 	
[OO 	
HttpGetOO	 
]OO 
[PP 	
ResponseCachePP	 
(PP 
LocationPP 
=PP  !!
ResponseCacheLocationPP" 7
.PP7 8
NonePP8 <
,PP< =
NoStorePP> E
=PPF G
truePPH L
)PPL M
]PPM N
publicQQ 
asyncQQ 
TaskQQ 
<QQ 
IActionResultQQ '
>QQ' (
	LoadRolesQQ) 2
(QQ2 3
)QQ3 4
{RR 	
varSS 
rolesSS 
=SS 
awaitSS 
_roleServiceSS *
.SS* +
GetAllRolesAsyncSS+ ;
(SS; <
)SS< =
.SS= >
ConfigureAwaitSS> L
(SSL M
falseSSM R
)SSR S
;SSS T
varTT 
resultTT 
=TT 
rolesTT 
.TT 
SelectTT %
(TT% &
rTT& '
=>TT( *
newTT+ .
{UU 
idVV 
=VV 
rVV 
.VV 
IdVV 
,VV 
nameWW 
=WW 
rWW 
.WW 
NameWW 
,WW 

created_byXX 
=XX 
rXX 
.XX 
	CreatedByXX (
,XX( )

created_onYY 
=YY 
rYY 
.YY 
	CreatedOnYY (
?YY( )
.YY) *
ToStringYY* 2
(YY2 3
$strYY3 H
)YYH I
??YYJ L
stringYYM S
.YYS T
EmptyYYT Y
,YYY Z

updated_byZZ 
=ZZ 
rZZ 
.ZZ 
	UpdatedByZZ (
,ZZ( )

updated_on[[ 
=[[ 
r[[ 
.[[ 
	UpdatedOn[[ (
?[[( )
.[[) *
ToString[[* 2
([[2 3
$str[[3 H
)[[H I
??[[J L
string[[M S
.[[S T
Empty[[T Y
,[[Y Z
isActive\\ 
=\\ 
r\\ 
.\\ 
IsActive\\ %
}]] 
)]] 
.]] 
ToList]] 
(]] 
)]] 
;]] 
return__ 
Json__ 
(__ 
result__ 
)__ 
;__  
}`` 	
[gg 	
HttpPostgg	 
]gg 
[hh 	
Systemhh	 
.hh 
Diagnosticshh 
.hh 
CodeAnalysishh (
.hh( )
SuppressMessagehh) 8
(hh8 9
$strhh9 C
,hhC D
$str	hhE á
,
hhá à
Justification
hhâ ñ
=
hhó ò
$str
hhô Ú
)
hhÚ Û
]
hhÛ Ù
publicii 
asyncii 
Taskii 
<ii 
IActionResultii '
>ii' (
SaveRoleii) 1
(ii1 2
[ii2 3
FromBodyii3 ;
]ii; <
RoleRequestDtoii= K
requestiiL S
)iiS T
{jj 	
varkk 
validationErrorkk 
=kk  !
ValidateModelStatekk" 4
(kk4 5
)kk5 6
;kk6 7
ifll 
(ll 
validationErrorll 
!=ll  "
nullll# '
)ll' (
{mm 
returnnn 
validationErrornn &
;nn& '
}oo 
ifqq 
(qq 
requestqq 
==qq 
nullqq 
)qq  
{rr 
returnss 
Jsonss 
(ss 
newss 
{ss  !
successss" )
=ss* +
falsess, 1
,ss1 2
messagess3 :
=ss; <%
InvalidRequestDataMessagess= V
,ssV W
	errorCodessX a
=ssb c
$strssd v
}ssw x
)ssx y
;ssy z
}tt 
varww 
currentRoleIdww 
=ww  
GetCurrentUserRoleIdww  4
(ww4 5
)ww5 6
;ww6 7
varxx 
hasPermissionxx 
=xx 
requestxx  '
.xx' (
Idxx( *
==xx+ -
$numxx. /
?yy 
awaityy &
CheckCreatePermissionAsyncyy 2
(yy2 3
currentRoleIdyy3 @
,yy@ A

ScreenNameyyB L
)yyL M
:zz 
awaitzz &
CheckUpdatePermissionAsynczz 2
(zz2 3
currentRoleIdzz3 @
,zz@ A

ScreenNamezzB L
)zzL M
;zzM N
if|| 
(|| 
!|| 
hasPermission|| 
)|| 
{}} 
Logger~~ 
.~~ 

LogWarning~~ !
(~~! "
$str~~" g
,~~g h
currentRoleId~~i v
??~~w y
$num~~z {
)~~{ |
;~~| }
return 
Json 
( 
new 
{  !
success" )
=* +
false, 1
,1 2
message3 :
=; <
NoPermissionMessage= P
,P Q
	errorCodeR [
=\ ]
$str^ i
}j k
)k l
;l m
}
ÄÄ 
var
ÇÇ 
userName
ÇÇ 
=
ÇÇ  
GetCurrentUserName
ÇÇ -
(
ÇÇ- .
)
ÇÇ. /
;
ÇÇ/ 0
var
ÉÉ 
currentRoleName
ÉÉ 
=
ÉÉ  !$
GetCurrentUserRoleName
ÉÉ" 8
(
ÉÉ8 9
)
ÉÉ9 :
;
ÉÉ: ;
var
ÑÑ 
result
ÑÑ 
=
ÑÑ 
await
ÑÑ 
_roleService
ÑÑ +
.
ÑÑ+ ,
SaveRoleAsync
ÑÑ, 9
(
ÑÑ9 :
request
ÑÑ: A
,
ÑÑA B
userName
ÑÑC K
)
ÑÑK L
.
ÑÑL M
ConfigureAwait
ÑÑM [
(
ÑÑ[ \
false
ÑÑ\ a
)
ÑÑa b
;
ÑÑb c
if
áá 
(
áá 
result
áá 
.
áá 
Success
áá 
)
áá 
{
àà 
if
ââ 
(
ââ 
request
ââ 
.
ââ 
Id
ââ 
==
ââ !
$num
ââ" #
)
ââ# $
{
ää 
Logger
ãã 
.
ãã 
LogInformation
ãã )
(
ãã) *
$str
ãã* q
,
ããq r
userName
åå  
,
åå  !
currentRoleName
åå" 1
,
åå1 2
request
åå3 :
.
åå: ;
Name
åå; ?
)
åå? @
;
åå@ A
}
çç 
else
éé 
{
èè 
Logger
êê 
.
êê 
LogInformation
êê )
(
êê) *
$strêê* Ä
,êêÄ Å
userName
ëë  
,
ëë  !
currentRoleName
ëë" 1
,
ëë1 2
request
ëë3 :
.
ëë: ;
Name
ëë; ?
,
ëë? @
request
ëëA H
.
ëëH I
Id
ëëI K
)
ëëK L
;
ëëL M
}
íí 
}
ìì 
if
ññ 
(
ññ 
result
ññ 
.
ññ 
Role
ññ 
!=
ññ 
null
ññ #
)
ññ# $
{
óó 
return
òò 
Json
òò 
(
òò 
new
òò 
{
ôô 
success
öö 
=
öö 
result
öö $
.
öö$ %
Success
öö% ,
,
öö, -
message
õõ 
=
õõ 
result
õõ $
.
õõ$ %
Message
õõ% ,
,
õõ, -
role
úú 
=
úú 
new
úú 
{
ùù 
id
ûû 
=
ûû 
result
ûû #
.
ûû# $
Role
ûû$ (
.
ûû( )
Id
ûû) +
,
ûû+ ,
name
üü 
=
üü 
result
üü %
.
üü% &
Role
üü& *
.
üü* +
Name
üü+ /
,
üü/ 0
isActive
††  
=
††! "
result
††# )
.
††) *
Role
††* .
.
††. /
IsActive
††/ 7
}
°° 
}
¢¢ 
)
¢¢ 
;
¢¢ 
}
££ 
return
•• 
Json
•• 
(
•• 
new
•• 
{
•• 
success
•• %
=
••& '
result
••( .
.
••. /
Success
••/ 6
,
••6 7
message
••8 ?
=
••@ A
result
••B H
.
••H I
Message
••I P
}
••Q R
)
••R S
;
••S T
}
¶¶ 	
[
≠≠ 	
HttpPost
≠≠	 
]
≠≠ 
[
ÆÆ 	
System
ÆÆ	 
.
ÆÆ 
Diagnostics
ÆÆ 
.
ÆÆ 
CodeAnalysis
ÆÆ (
.
ÆÆ( )
SuppressMessage
ÆÆ) 8
(
ÆÆ8 9
$str
ÆÆ9 C
,
ÆÆC D
$strÆÆE á
,ÆÆá à
JustificationÆÆâ ñ
=ÆÆó ò
$strÆÆô Ú
)ÆÆÚ Û
]ÆÆÛ Ù
public
ØØ 
async
ØØ 
Task
ØØ 
<
ØØ 
IActionResult
ØØ '
>
ØØ' (

DeleteRole
ØØ) 3
(
ØØ3 4
[
ØØ4 5
FromBody
ØØ5 =
]
ØØ= >
DeleteRoleRequest
ØØ? P
request
ØØQ X
)
ØØX Y
{
∞∞ 	
var
±± 
validationError
±± 
=
±±  ! 
ValidateModelState
±±" 4
(
±±4 5
)
±±5 6
;
±±6 7
if
≤≤ 
(
≤≤ 
validationError
≤≤ 
!=
≤≤  "
null
≤≤# '
)
≤≤' (
{
≥≥ 
return
¥¥ 
validationError
¥¥ &
;
¥¥& '
}
µµ 
if
∑∑ 
(
∑∑ 
request
∑∑ 
==
∑∑ 
null
∑∑ 
||
∑∑  "
request
∑∑# *
.
∑∑* +
Id
∑∑+ -
<=
∑∑. 0
$num
∑∑1 2
)
∑∑2 3
{
∏∏ 
return
ππ 
Json
ππ 
(
ππ 
new
ππ 
{
ππ  !
success
ππ" )
=
ππ* +
false
ππ, 1
,
ππ1 2
message
ππ3 :
=
ππ; <'
InvalidRequestDataMessage
ππ= V
,
ππV W
	errorCode
ππX a
=
ππb c
$str
ππd v
}
ππw x
)
ππx y
;
ππy z
}
∫∫ 
var
ΩΩ 
currentRoleId
ΩΩ 
=
ΩΩ "
GetCurrentUserRoleId
ΩΩ  4
(
ΩΩ4 5
)
ΩΩ5 6
;
ΩΩ6 7
var
ææ 
permissionError
ææ 
=
ææ  !
await
ææ" '%
ValidatePermissionAsync
ææ( ?
(
ææ? @
currentRoleId
ææ@ M
,
ææM N

ScreenName
ææO Y
,
ææY Z
$str
ææ[ g
,
ææg h
requiresDelete
ææi w
:
ææw x
true
ææy }
)
ææ} ~
;
ææ~ 
if
øø 
(
øø 
permissionError
øø 
!=
øø  "
null
øø# '
)
øø' (
{
¿¿ 
return
¡¡ 
permissionError
¡¡ &
;
¡¡& '
}
¬¬ 
var
ƒƒ 
userName
ƒƒ 
=
ƒƒ  
GetCurrentUserName
ƒƒ -
(
ƒƒ- .
)
ƒƒ. /
;
ƒƒ/ 0
var
≈≈ 
currentRoleName
≈≈ 
=
≈≈  !$
GetCurrentUserRoleName
≈≈" 8
(
≈≈8 9
)
≈≈9 :
;
≈≈: ;
var
∆∆ 
role
∆∆ 
=
∆∆ 
await
∆∆ 
_roleService
∆∆ )
.
∆∆) *
GetRoleByIdAsync
∆∆* :
(
∆∆: ;
request
∆∆; B
.
∆∆B C
Id
∆∆C E
)
∆∆E F
.
∆∆F G
ConfigureAwait
∆∆G U
(
∆∆U V
false
∆∆V [
)
∆∆[ \
;
∆∆\ ]
var
«« 
roleName
«« 
=
«« 
role
«« 
?
««  
.
««  !
Name
««! %
??
««& (
UnknownRoleName
««) 8
;
««8 9
var
…… 
result
…… 
=
…… 
await
…… 
_roleService
…… +
.
……+ ,
DeleteRoleAsync
……, ;
(
……; <
request
……< C
.
……C D
Id
……D F
,
……F G
userName
……H P
,
……P Q
request
……R Y
.
……Y Z
DeletePermissions
……Z k
)
……k l
.
……l m
ConfigureAwait
……m {
(
……{ |
false……| Å
)……Å Ç
;……Ç É
if
ÃÃ 
(
ÃÃ 
result
ÃÃ 
.
ÃÃ 
Success
ÃÃ 
)
ÃÃ 
{
ÕÕ 
Logger
ŒŒ 
.
ŒŒ 
LogInformation
ŒŒ %
(
ŒŒ% &
$str
ŒŒ& |
,
ŒŒ| }
userName
œœ 
,
œœ 
currentRoleName
œœ -
,
œœ- .
roleName
œœ/ 7
,
œœ7 8
request
œœ9 @
.
œœ@ A
Id
œœA C
)
œœC D
;
œœD E
}
–– 
return
““ 
Json
““ 
(
““ 
new
““ 
{
““ 
success
““ %
=
““& '
result
““( .
.
““. /
Success
““/ 6
,
““6 7
message
““8 ?
=
““@ A
result
““B H
.
““H I
Message
““I P
}
““Q R
)
““R S
;
““S T
}
”” 	
[
⁄⁄ 	
HttpPost
⁄⁄	 
]
⁄⁄ 
[
€€ 	
System
€€	 
.
€€ 
Diagnostics
€€ 
.
€€ 
CodeAnalysis
€€ (
.
€€( )
SuppressMessage
€€) 8
(
€€8 9
$str
€€9 C
,
€€C D
$str€€E á
,€€á à
Justification€€â ñ
=€€ó ò
$str€€ô Ú
)€€Ú Û
]€€Û Ù
public
‹‹ 
async
‹‹ 
Task
‹‹ 
<
‹‹ 
IActionResult
‹‹ '
>
‹‹' (
ActivateRole
‹‹) 5
(
‹‹5 6
[
‹‹6 7
FromBody
‹‹7 ?
]
‹‹? @!
ActivateRoleRequest
‹‹A T
request
‹‹U \
)
‹‹\ ]
{
›› 	
var
ﬁﬁ 
validationError
ﬁﬁ 
=
ﬁﬁ  ! 
ValidateModelState
ﬁﬁ" 4
(
ﬁﬁ4 5
)
ﬁﬁ5 6
;
ﬁﬁ6 7
if
ﬂﬂ 
(
ﬂﬂ 
validationError
ﬂﬂ 
!=
ﬂﬂ  "
null
ﬂﬂ# '
)
ﬂﬂ' (
{
‡‡ 
return
·· 
validationError
·· &
;
··& '
}
‚‚ 
if
‰‰ 
(
‰‰ 
request
‰‰ 
==
‰‰ 
null
‰‰ 
||
‰‰  "
request
‰‰# *
.
‰‰* +
Id
‰‰+ -
<=
‰‰. 0
$num
‰‰1 2
)
‰‰2 3
{
ÂÂ 
return
ÊÊ 
Json
ÊÊ 
(
ÊÊ 
new
ÊÊ 
{
ÊÊ  !
success
ÊÊ" )
=
ÊÊ* +
false
ÊÊ, 1
,
ÊÊ1 2
message
ÊÊ3 :
=
ÊÊ; <'
InvalidRequestDataMessage
ÊÊ= V
,
ÊÊV W
	errorCode
ÊÊX a
=
ÊÊb c
$str
ÊÊd v
}
ÊÊw x
)
ÊÊx y
;
ÊÊy z
}
ÁÁ 
var
ÍÍ 
currentRoleId
ÍÍ 
=
ÍÍ "
GetCurrentUserRoleId
ÍÍ  4
(
ÍÍ4 5
)
ÍÍ5 6
;
ÍÍ6 7
var
ÎÎ 
permissionError
ÎÎ 
=
ÎÎ  !
await
ÎÎ" '%
ValidatePermissionAsync
ÎÎ( ?
(
ÎÎ? @
currentRoleId
ÎÎ@ M
,
ÎÎM N

ScreenName
ÎÎO Y
,
ÎÎY Z
$str
ÎÎ[ i
,
ÎÎi j
requiresUpdate
ÎÎk y
:
ÎÎy z
true
ÎÎ{ 
)ÎÎ Ä
;ÎÎÄ Å
if
ÏÏ 
(
ÏÏ 
permissionError
ÏÏ 
!=
ÏÏ  "
null
ÏÏ# '
)
ÏÏ' (
{
ÌÌ 
return
ÓÓ 
permissionError
ÓÓ &
;
ÓÓ& '
}
ÔÔ 
var
ÒÒ 
userName
ÒÒ 
=
ÒÒ  
GetCurrentUserName
ÒÒ -
(
ÒÒ- .
)
ÒÒ. /
;
ÒÒ/ 0
var
ÚÚ 
currentRoleName
ÚÚ 
=
ÚÚ  !$
GetCurrentUserRoleName
ÚÚ" 8
(
ÚÚ8 9
)
ÚÚ9 :
;
ÚÚ: ;
var
ÙÙ 
result
ÙÙ 
=
ÙÙ 
await
ÙÙ 
_roleService
ÙÙ +
.
ÙÙ+ ,
ActivateRoleAsync
ÙÙ, =
(
ÙÙ= >
request
ÙÙ> E
.
ÙÙE F
Id
ÙÙF H
,
ÙÙH I
userName
ÙÙJ R
)
ÙÙR S
.
ÙÙS T
ConfigureAwait
ÙÙT b
(
ÙÙb c
false
ÙÙc h
)
ÙÙh i
;
ÙÙi j
string
˜˜ 
roleName
˜˜ 
;
˜˜ 
if
¯¯ 
(
¯¯ 
result
¯¯ 
.
¯¯ 
Success
¯¯ 
)
¯¯ 
{
˘˘ 
var
˙˙ 
role
˙˙ 
=
˙˙ 
await
˙˙  
_roleService
˙˙! -
.
˙˙- .
GetRoleByIdAsync
˙˙. >
(
˙˙> ?
request
˙˙? F
.
˙˙F G
Id
˙˙G I
)
˙˙I J
.
˙˙J K
ConfigureAwait
˙˙K Y
(
˙˙Y Z
false
˙˙Z _
)
˙˙_ `
;
˙˙` a
roleName
˚˚ 
=
˚˚ 
role
˚˚ 
?
˚˚  
.
˚˚  !
Name
˚˚! %
??
˚˚& (
UnknownRoleName
˚˚) 8
;
˚˚8 9
}
¸¸ 
else
˝˝ 
{
˛˛ 
var
ÄÄ 
allRoles
ÄÄ 
=
ÄÄ 
await
ÄÄ $
_roleService
ÄÄ% 1
.
ÄÄ1 2
GetAllRolesAsync
ÄÄ2 B
(
ÄÄB C
)
ÄÄC D
.
ÄÄD E
ConfigureAwait
ÄÄE S
(
ÄÄS T
false
ÄÄT Y
)
ÄÄY Z
;
ÄÄZ [
var
ÅÅ 
role
ÅÅ 
=
ÅÅ 
allRoles
ÅÅ #
.
ÅÅ# $
FirstOrDefault
ÅÅ$ 2
(
ÅÅ2 3
r
ÅÅ3 4
=>
ÅÅ5 7
r
ÅÅ8 9
.
ÅÅ9 :
Id
ÅÅ: <
==
ÅÅ= ?
request
ÅÅ@ G
.
ÅÅG H
Id
ÅÅH J
)
ÅÅJ K
;
ÅÅK L
roleName
ÇÇ 
=
ÇÇ 
role
ÇÇ 
?
ÇÇ  
.
ÇÇ  !
Name
ÇÇ! %
??
ÇÇ& (
UnknownRoleName
ÇÇ) 8
;
ÇÇ8 9
}
ÉÉ 
if
ÜÜ 
(
ÜÜ 
result
ÜÜ 
.
ÜÜ 
Success
ÜÜ 
)
ÜÜ 
{
áá 
Logger
àà 
.
àà 
LogInformation
àà %
(
àà% &
$str
àà& ~
,
àà~ 
userName
ââ 
,
ââ 
currentRoleName
ââ -
,
ââ- .
roleName
ââ/ 7
,
ââ7 8
request
ââ9 @
.
ââ@ A
Id
ââA C
)
ââC D
;
ââD E
}
ää 
return
åå 
Json
åå 
(
åå 
new
åå 
{
åå 
success
åå %
=
åå& '
result
åå( .
.
åå. /
Success
åå/ 6
,
åå6 7
message
åå8 ?
=
åå@ A
result
ååB H
.
ååH I
Message
ååI P
}
ååQ R
)
ååR S
;
ååS T
}
çç 	
}
éé 
}èè ‚`
fD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Controllers\Security\BaseSecurityController.cs
	namespace 	!
ThresholdOptimization
 
.  
Controllers  +
.+ ,
Security, 4
{ 
public

 

abstract

 
class

 "
BaseSecurityController

 0
:

1 2

Controller

3 =
{ 
	protected 
readonly 
IPermissionService -
PermissionService. ?
;? @
	protected 
readonly 
ILogger "
Logger# )
;) *
	protected 
const 
string %
InvalidRequestDataMessage 8
=9 :
$str; R
;R S
	protected 
const 
string 

SystemUser )
=* +
$str, 4
;4 5
	protected 
const 
string 
NoPermissionMessage 2
=3 4
$str5 i
;i j
	protected 
const 
string 
UnknownRoleName .
=/ 0
$str1 :
;: ;
	protected 
const 
string 
RoleIdClaimType .
=/ 0
$str1 9
;9 :
	protected 
const 
string 
RoleNameClaimType 0
=1 2
$str3 =
;= >
	protected "
BaseSecurityController (
(( )
IPermissionService 
permissionService 0
,0 1
ILogger 
logger 
) 
{ 	
PermissionService 
= 
permissionService  1
??2 4
throw5 :
new; >!
ArgumentNullException? T
(T U
nameofU [
([ \
permissionService\ m
)m n
)n o
;o p
Logger   
=   
logger   
??   
throw   $
new  % (!
ArgumentNullException  ) >
(  > ?
nameof  ? E
(  E F
logger  F L
)  L M
)  M N
;  N O
}!! 	
	protected&& 
IActionResult&& 
?&&  
ValidateModelState&&! 3
(&&3 4
)&&4 5
{'' 	
if(( 
((( 
!(( 

ModelState(( 
.(( 
IsValid(( #
)((# $
{)) 
return** 
Json** 
(** 
new** 
{**  !
success**" )
=*** +
false**, 1
,**1 2
message**3 :
=**; <%
InvalidRequestDataMessage**= V
,**V W
	errorCode**X a
=**b c
$str**d v
}**w x
)**x y
;**y z
}++ 
return,, 
null,, 
;,, 
}-- 	
	protected22 
int22 
?22  
GetCurrentUserRoleId22 +
(22+ ,
)22, -
{33 	
var44 
roleIdClaim44 
=44 
User44 "
.44" #
	FindFirst44# ,
(44, -
RoleIdClaimType44- <
)44< =
?44= >
.44> ?
Value44? D
;44D E
if55 
(55 
int55 
.55 
TryParse55 
(55 
roleIdClaim55 (
,55( )
out55* -
int55. 1
roleId552 8
)558 9
)559 :
{66 
return77 
roleId77 
;77 
}88 
return99 
null99 
;99 
}:: 	
	protected?? 
string?? 
GetCurrentUserName?? +
(??+ ,
)??, -
{@@ 	
returnAA 
UserAA 
.AA 
IdentityAA  
?AA  !
.AA! "
NameAA" &
??AA' )

SystemUserAA* 4
;AA4 5
}BB 	
	protectedGG 
stringGG "
GetCurrentUserRoleNameGG /
(GG/ 0
)GG0 1
{HH 	
returnII 
UserII 
.II 
	FindFirstII !
(II! "
RoleNameClaimTypeII" 3
)II3 4
?II4 5
.II5 6
ValueII6 ;
??II< >
UnknownRoleNameII? N
;IIN O
}JJ 	
	protectedOO 
asyncOO 
TaskOO 
<OO 
boolOO !
>OO! "&
CheckCreatePermissionAsyncOO# =
(OO= >
intOO> A
?OOA B
currentRoleIdOOC P
,OOP Q
stringOOR X

screenNameOOY c
)OOc d
{PP 	
ifQQ 
(QQ 
currentRoleIdQQ 
==QQ  
nullQQ! %
)QQ% &
{RR 
returnSS 
falseSS 
;SS 
}TT 
returnUU 
awaitUU 
PermissionServiceUU *
.UU* +
CanCreateAsyncUU+ 9
(UU9 :
currentRoleIdUU: G
.UUG H
ValueUUH M
,UUM N

screenNameUUO Y
)UUY Z
.UUZ [
ConfigureAwaitUU[ i
(UUi j
falseUUj o
)UUo p
;UUp q
}VV 	
	protected[[ 
async[[ 
Task[[ 
<[[ 
bool[[ !
>[[! "&
CheckUpdatePermissionAsync[[# =
([[= >
int[[> A
?[[A B
currentRoleId[[C P
,[[P Q
string[[R X

screenName[[Y c
)[[c d
{\\ 	
if]] 
(]] 
currentRoleId]] 
==]]  
null]]! %
)]]% &
{^^ 
return__ 
false__ 
;__ 
}`` 
returnaa 
awaitaa 
PermissionServiceaa *
.aa* +
CanUpdateAsyncaa+ 9
(aa9 :
currentRoleIdaa: G
.aaG H
ValueaaH M
,aaM N

screenNameaaO Y
)aaY Z
.aaZ [
ConfigureAwaitaa[ i
(aai j
falseaaj o
)aao p
;aap q
}bb 	
	protectedgg 
asyncgg 
Taskgg 
<gg 
boolgg !
>gg! "&
CheckDeletePermissionAsyncgg# =
(gg= >
intgg> A
?ggA B
currentRoleIdggC P
,ggP Q
stringggR X

screenNameggY c
)ggc d
{hh 	
ifii 
(ii 
currentRoleIdii 
==ii  
nullii! %
)ii% &
{jj 
returnkk 
falsekk 
;kk 
}ll 
returnmm 
awaitmm 
PermissionServicemm *
.mm* +
CanDeleteAsyncmm+ 9
(mm9 :
currentRoleIdmm: G
.mmG H
ValuemmH M
,mmM N

screenNamemmO Y
)mmY Z
.mmZ [
ConfigureAwaitmm[ i
(mmi j
falsemmj o
)mmo p
;mmp q
}nn 	
	protectedss 
asyncss 
Taskss 
<ss 
IActionResultss *
?ss* +
>ss+ ,#
ValidatePermissionAsyncss- D
(ssD E
intssE H
?ssH I
currentRoleIdssJ W
,ssW X
stringssY _

screenNamess` j
,ssj k
stringssl r
	operationsss |
,ss| }
bool	ss~ Ç
requiresCreate
ssÉ ë
=
ssí ì
false
ssî ô
,
ssô ö
bool
ssõ ü
requiresUpdate
ss† Æ
=
ssØ ∞
false
ss± ∂
,
ss∂ ∑
bool
ss∏ º
requiresDelete
ssΩ À
=
ssÃ Õ
false
ssŒ ”
)
ss” ‘
{tt 	
ifuu 
(uu 
currentRoleIduu 
==uu  
nulluu! %
)uu% &
{vv 
returnww 
Jsonww 
(ww 
newww 
{ww  !
successww" )
=ww* +
falseww, 1
,ww1 2
messageww3 :
=ww; <
NoPermissionMessageww= P
,wwP Q
	errorCodewwR [
=ww\ ]
$strww^ i
}wwj k
)wwk l
;wwl m
}xx 
boolzz 
hasPermissionzz 
=zz  
falsezz! &
;zz& '
if{{ 
({{ 
requiresCreate{{ 
){{ 
{|| 
hasPermission}} 
=}} 
await}}  %&
CheckCreatePermissionAsync}}& @
(}}@ A
currentRoleId}}A N
,}}N O

screenName}}P Z
)}}Z [
;}}[ \
}~~ 
if 
( 
requiresUpdate 
&& !
!" #
hasPermission# 0
)0 1
{
ÄÄ 
hasPermission
ÅÅ 
=
ÅÅ 
await
ÅÅ  %(
CheckUpdatePermissionAsync
ÅÅ& @
(
ÅÅ@ A
currentRoleId
ÅÅA N
,
ÅÅN O

screenName
ÅÅP Z
)
ÅÅZ [
;
ÅÅ[ \
}
ÇÇ 
if
ÉÉ 
(
ÉÉ 
requiresDelete
ÉÉ 
&&
ÉÉ !
!
ÉÉ" #
hasPermission
ÉÉ# 0
)
ÉÉ0 1
{
ÑÑ 
hasPermission
ÖÖ 
=
ÖÖ 
await
ÖÖ  %(
CheckDeletePermissionAsync
ÖÖ& @
(
ÖÖ@ A
currentRoleId
ÖÖA N
,
ÖÖN O

screenName
ÖÖP Z
)
ÖÖZ [
;
ÖÖ[ \
}
ÜÜ 
if
àà 
(
àà 
!
àà 
hasPermission
àà 
)
àà 
{
ââ 
Logger
ää 
.
ää 

LogWarning
ää !
(
ää! "
$str
ää" l
,
ääl m
GetType
ãã 
(
ãã 
)
ãã 
.
ãã 
Name
ãã "
,
ãã" #
	operation
ãã$ -
,
ãã- .
currentRoleId
ãã/ <
)
ãã< =
;
ãã= >
return
åå 
Json
åå 
(
åå 
new
åå 
{
åå  !
success
åå" )
=
åå* +
false
åå, 1
,
åå1 2
message
åå3 :
=
åå; <!
NoPermissionMessage
åå= P
,
ååP Q
	errorCode
ååR [
=
åå\ ]
$str
åå^ i
}
ååj k
)
ååk l
;
åål m
}
çç 
return
èè 
null
èè 
;
èè 
}
êê 	
	protected
ïï 
async
ïï 
Task
ïï (
SetViewBagPermissionsAsync
ïï 7
(
ïï7 8
string
ïï8 >

screenName
ïï? I
)
ïïI J
{
ññ 	
var
óó 
roleId
óó 
=
óó "
GetCurrentUserRoleId
óó -
(
óó- .
)
óó. /
;
óó/ 0
if
òò 
(
òò 
roleId
òò 
.
òò 
HasValue
òò 
)
òò  
{
ôô 
var
öö 

permission
öö 
=
öö  
await
öö! &
PermissionService
öö' 8
.
öö8 9 
GetPermissionAsync
öö9 K
(
ööK L
roleId
ööL R
.
ööR S
Value
ööS X
,
ööX Y

screenName
ööZ d
)
ööd e
.
ööe f
ConfigureAwait
ööf t
(
ööt u
false
ööu z
)
ööz {
;
öö{ |
ViewBag
õõ 
.
õõ 
	CanCreate
õõ !
=
õõ" #

permission
õõ$ .
?
õõ. /
.
õõ/ 0
	CanCreate
õõ0 9
??
õõ: <
false
õõ= B
;
õõB C
ViewBag
úú 
.
úú 
	CanUpdate
úú !
=
úú" #

permission
úú$ .
?
úú. /
.
úú/ 0
	CanUpdate
úú0 9
??
úú: <
false
úú= B
;
úúB C
ViewBag
ùù 
.
ùù 
	CanDelete
ùù !
=
ùù" #

permission
ùù$ .
?
ùù. /
.
ùù/ 0
	CanDelete
ùù0 9
??
ùù: <
false
ùù= B
;
ùùB C
}
ûû 
else
üü 
{
†† 
ViewBag
°° 
.
°° 
	CanCreate
°° !
=
°°" #
false
°°$ )
;
°°) *
ViewBag
¢¢ 
.
¢¢ 
	CanUpdate
¢¢ !
=
¢¢" #
false
¢¢$ )
;
¢¢) *
ViewBag
££ 
.
££ 
	CanDelete
££ !
=
££" #
false
££$ )
;
££) *
}
§§ 
}
•• 	
}
¶¶ 
}ßß ı!
UD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Controllers\MenuController.cs
	namespace 	!
ThresholdOptimization
 
.  
Controllers  +
{		 
[ 
	Authorize 
( 
Policy 
= 
PolicyConstants '
.' (

BasePolicy( 2
)2 3
]3 4
public 

class 
MenuController 
:  !

Controller" ,
{ 
private 
readonly 
IPermissionService +
_permissionService, >
;> ?
private 
readonly 
ILogger  
<  !
MenuController! /
>/ 0
_logger1 8
;8 9
public 
MenuController 
( 
IPermissionService 
permissionService 0
,0 1
ILogger 
< 
MenuController "
>" #
logger$ *
)* +
{ 	
_permissionService 
=  
permissionService! 2
??3 5
throw6 ;
new< ?!
ArgumentNullException@ U
(U V
nameofV \
(\ ]
permissionService] n
)n o
)o p
;p q
_logger 
= 
logger 
?? 
throw  %
new& )!
ArgumentNullException* ?
(? @
nameof@ F
(F G
loggerG M
)M N
)N O
;O P
} 	
[$$ 	
HttpGet$$	 
]$$ 
[%% 	
ResponseCache%%	 
(%% 
Location%% 
=%%  !!
ResponseCacheLocation%%" 7
.%%7 8
None%%8 <
,%%< =
NoStore%%> E
=%%F G
true%%H L
)%%L M
]%%M N
public&& 
async&& 
Task&& 
<&& 
IActionResult&& '
>&&' ( 
GetAccessibleScreens&&) =
(&&= >
)&&> ?
{'' 	
var(( 
roleIdClaim(( 
=(( 
User(( "
.((" #
	FindFirst((# ,
(((, -
$str((- 5
)((5 6
??((7 9
User((: >
.((> ?
	FindFirst((? H
(((H I

ClaimTypes((I S
.((S T
NameIdentifier((T b
)((b c
;((c d
if)) 
()) 
roleIdClaim)) 
==)) 
null)) #
||))$ &
!))' (
int))( +
.))+ ,
TryParse)), 4
())4 5
roleIdClaim))5 @
.))@ A
Value))A F
,))F G
out))H K
int))L O
roleId))P V
)))V W
)))W X
{** 
_logger++ 
.++ 

LogWarning++ "
(++" #
$str++# U
)++U V
;++V W
return,, 
Json,, 
(,, 
new,, 
{,,  !
success,," )
=,,* +
false,,, 1
,,,1 2
message,,3 :
=,,; <
$str,,= O
,,,O P
	errorCode,,Q Z
=,,[ \
$str,,] o
},,p q
),,q r
;,,r s
}-- 
var// 
accessibleScreens// !
=//" #
await//$ )
_permissionService//* <
.00 )
GetAccessibleScreenNamesAsync00 .
(00. /
roleId00/ 5
)005 6
.11 
ConfigureAwait11 
(11  
false11  %
)11% &
;11& '
_logger33 
.33 
LogDebug33 
(33 
$str33 j
,33j k
accessibleScreens44 !
.44! "
Count44" '
(44' (
)44( )
,44) *
roleId44+ 1
)441 2
;442 3
return66 
Json66 
(66 
new66 
{77 
success88 
=88 
true88 
,88 
message99 
=99 
$str99 7
,997 8
accessibleScreens:: !
=::" #
accessibleScreens::$ 5
.::5 6
ToList::6 <
(::< =
)::= >
};; 
);; 
;;; 
}<< 	
}== 
}>> Ó
VD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Controllers\ErrorController.cs
	namespace 	!
ThresholdOptimization
 
.  
Controllers  +
{ 
[ 
AllowAnonymous 
] 
public 

class 
ErrorController  
:! "

Controller# -
{ 
private 
readonly 
ILogger  
<  !
ErrorController! 0
>0 1
_logger2 9
;9 :
public 
ErrorController 
( 
ILogger &
<& '
ErrorController' 6
>6 7
logger8 >
)> ?
{ 	
_logger 
= 
logger 
?? 
throw  %
new& )!
ArgumentNullException* ?
(? @
nameof@ F
(F G
loggerG M
)M N
)N O
;O P
} 	
[ 	
ResponseCache	 
( 
Duration 
=  !
$num" #
,# $
Location% -
=. /!
ResponseCacheLocation0 E
.E F
NoneF J
,J K
NoStoreL S
=T U
trueV Z
)Z [
][ \
public 
IActionResult 
Index "
(" #
)# $
{ 	
var 
	requestId 
= 
Activity $
.$ %
Current% ,
?, -
.- .
Id. 0
??1 3
HttpContext4 ?
.? @
TraceIdentifier@ O
;O P
_logger 
. 
LogError 
( 
$str K
,K L
	requestIdM V
)V W
;W X
return   
View   
(   
$str   5
,  5 6
new  7 :
ErrorViewModel  ; I
{  J K
	RequestId  L U
=  V W
	requestId  X a
}  b c
)  c d
;  d e
}!! 	
}"" 
}## ™
`D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Authorization\ScreenAccessRequirement.cs
	namespace 	!
ThresholdOptimization
 
.  
Authorization  -
{ 
public		 

class		 #
ScreenAccessRequirement		 (
:		) *%
IAuthorizationRequirement		+ D
{

 
public 
string 

ScreenName  
{! "
get# &
;& '
}( )
public #
ScreenAccessRequirement &
(& '
string' -

screenName. 8
)8 9
{ 	

ScreenName 
= 

screenName #
??$ &
throw' ,
new- 0!
ArgumentNullException1 F
(F G
nameofG M
(M N

screenNameN X
)X Y
)Y Z
;Z [
} 	
} 
} ±+
\D:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Authorization\ScreenAccessHandler.cs
	namespace 	!
ThresholdOptimization
 
.  
Authorization  -
{ 
public

 

class

 
ScreenAccessHandler

 $
:

% & 
AuthorizationHandler

' ;
<

; <#
ScreenAccessRequirement

< S
>

S T
{ 
private 
readonly 
IPermissionService +
_permissionService, >
;> ?
private 
readonly 
ILogger  
<  !
ScreenAccessHandler! 4
>4 5
_logger6 =
;= >
public 
ScreenAccessHandler "
(" #
IPermissionService 
permissionService 0
,0 1
ILogger 
< 
ScreenAccessHandler '
>' (
logger) /
)/ 0
{ 	
_permissionService 
=  
permissionService! 2
??3 5
throw6 ;
new< ?!
ArgumentNullException@ U
(U V
nameofV \
(\ ]
permissionService] n
)n o
)o p
;p q
_logger 
= 
logger 
?? 
throw  %
new& )!
ArgumentNullException* ?
(? @
nameof@ F
(F G
loggerG M
)M N
)N O
;O P
} 	
	protected## 
override## 
async##  
Task##! %"
HandleRequirementAsync##& <
(##< ='
AuthorizationHandlerContext$$ '
context$$( /
,$$/ 0#
ScreenAccessRequirement%% #
requirement%%$ /
)%%/ 0
{&& 	
try'' 
{(( 
var)) 
roleIdClaim)) 
=))  !
context))" )
.))) *
User))* .
.)). /
	FindFirst))/ 8
())8 9
$str))9 A
)))A B
?))B C
.))C D
Value))D I
;))I J
var** 
roleNameClaim** !
=**" #
context**$ +
.**+ ,
User**, 0
.**0 1
	FindFirst**1 :
(**: ;
$str**; E
)**E F
?**F G
.**G H
Value**H M
;**M N
_logger,, 
.,, 
LogDebug,,  
(,,  !
$str-- o
,--o p
roleIdClaim.. 
,..  
roleNameClaim..! .
,... /
requirement..0 ;
...; <

ScreenName..< F
)..F G
;..G H
if00 
(00 
string00 
.00 
IsNullOrWhiteSpace00 -
(00- .
roleIdClaim00. 9
)009 :
)00: ;
{11 
_logger22 
.22 
LogDebug22 $
(22$ %
$str22% L
)22L M
;22M N
context33 
.33 
Fail33  
(33  !
)33! "
;33" #
return44 
;44 
}55 
if77 
(77 
!77 
int77 
.77 
TryParse77 !
(77! "
roleIdClaim77" -
,77- .
out77/ 2
int773 6
roleId777 =
)77= >
)77> ?
{88 
_logger99 
.99 
LogDebug99 $
(99$ %
$str99% J
,99J K
roleIdClaim99L W
)99W X
;99X Y
context:: 
.:: 
Fail::  
(::  !
)::! "
;::" #
return;; 
;;; 
}<< 
var>> 
	hasAccess>> 
=>> 
await>>  %
_permissionService>>& 8
.??  
HasScreenAccessAsync?? )
(??) *
roleId??* 0
,??0 1
requirement??2 =
.??= >

ScreenName??> H
)??H I
.@@ 
ConfigureAwait@@ #
(@@# $
false@@$ )
)@@) *
;@@* +
ifBB 
(BB 
	hasAccessBB 
)BB 
{CC 
_loggerDD 
.DD 
LogDebugDD $
(DD$ %
$strEE r
,EEr s
roleIdFF 
,FF 
roleNameClaimFF  -
,FF- .
requirementFF/ :
.FF: ;

ScreenNameFF; E
)FFE F
;FFF G
contextGG 
.GG 
SucceedGG #
(GG# $
requirementGG$ /
)GG/ 0
;GG0 1
}HH 
elseII 
{JJ 
_loggerKK 
.KK 

LogWarningKK &
(KK& '
$strLL s
+LLt u
$strMM x
,MMx y
roleIdNN 
,NN 
roleNameClaimNN  -
,NN- .
requirementNN/ :
.NN: ;

ScreenNameNN; E
)NNE F
;NNF G
contextOO 
.OO 
FailOO  
(OO  !
)OO! "
;OO" #
}PP 
}QQ 
catchRR 
(RR 
	ExceptionRR 
exRR 
)RR  
{SS 
_loggerTT 
.TT 
LogErrorTT  
(TT  !
exTT! #
,TT# $
$strUU O
,UUO P
requirementVV 
.VV  

ScreenNameVV  *
)VV* +
;VV+ ,
contextWW 
.WW 
FailWW 
(WW 
)WW 
;WW 
}XX 
}YY 	
}ZZ 
}[[ ‰
dD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Authentication\TokenAuthenticationOptions.cs
	namespace 	!
ThresholdOptimization
 
.  
Authentication  .
{ 
[ 
SuppressMessage 
( 
$str "
," #
$str$ +
,+ ,
Justification- :
=; <
$str	= Œ
)
Œ œ
]
œ –
public 

class &
TokenAuthenticationOptions +
:, -'
AuthenticationSchemeOptions. I
{ 
} 
} ÿn
dD:\M-Projects\Threshold_Optimizer\ThresholdOptimization\Authentication\TokenAuthenticationHandler.cs
	namespace

 	!
ThresholdOptimization


 
.

  
Authentication

  .
{ 
public 

class &
TokenAuthenticationHandler +
:, -!
AuthenticationHandler. C
<C D&
TokenAuthenticationOptionsD ^
>^ _
{ 
private 
readonly 
ITokenService &
_tokenService' 4
;4 5
private 
readonly 
IRoleRepository (
_roleRepository) 8
;8 9
private 
readonly !
IPermissionRepository .!
_permissionRepository/ D
;D E
private 
readonly 
ILogger  
<  !&
TokenAuthenticationHandler! ;
>; <
_logger= D
;D E
public!! &
TokenAuthenticationHandler!! )
(!!) *
IOptionsMonitor"" 
<"" &
TokenAuthenticationOptions"" 6
>""6 7
options""8 ?
,""? @
ILoggerFactory## 
logger## !
,##! "

UrlEncoder$$ 
encoder$$ 
,$$ 
ITokenService%% 
tokenService%% &
,%%& '
IRoleRepository&& 
roleRepository&& *
,&&* +!
IPermissionRepository'' ! 
permissionRepository''" 6
)''6 7
:(( 
base(( 
((( 
options(( 
,(( 
logger(( "
,((" #
encoder(($ +
)((+ ,
{)) 	
_tokenService** 
=** 
tokenService** (
??**) +
throw**, 1
new**2 5!
ArgumentNullException**6 K
(**K L
nameof**L R
(**R S
tokenService**S _
)**_ `
)**` a
;**a b
_roleRepository++ 
=++ 
roleRepository++ ,
??++- /
throw++0 5
new++6 9!
ArgumentNullException++: O
(++O P
nameof++P V
(++V W
roleRepository++W e
)++e f
)++f g
;++g h!
_permissionRepository,, !
=,," # 
permissionRepository,,$ 8
??,,9 ;
throw,,< A
new,,B E!
ArgumentNullException,,F [
(,,[ \
nameof,,\ b
(,,b c 
permissionRepository,,c w
),,w x
),,x y
;,,y z
_logger-- 
=-- 
logger-- 
.-- 
CreateLogger-- )
<--) *&
TokenAuthenticationHandler--* D
>--D E
(--E F
)--F G
;--G H
}.. 	
	protected44 
override44 
async44  
Task44! %
<44% &
AuthenticateResult44& 8
>448 9#
HandleAuthenticateAsync44: Q
(44Q R
)44R S
{55 	
try66 
{77 
var99 
token99 
=99 
_tokenService99 )
.99) *
ExtractToken99* 6
(996 7
Request997 >
)99> ?
;99? @
if;; 
(;; 
string;; 
.;; 
IsNullOrWhiteSpace;; -
(;;- .
token;;. 3
);;3 4
);;4 5
{<< 
return== 
AuthenticateResult== -
.==- .
NoResult==. 6
(==6 7
)==7 8
;==8 9
}>> 
varAA 
isValidAA 
=AA 
_tokenServiceAA +
.AA+ ,
ValidateTokenAA, 9
(AA9 :
tokenAA: ?
)AA? @
;AA@ A
ifBB 
(BB 
!BB 
isValidBB 
)BB 
{CC 
_loggerDD 
.DD 

LogWarningDD &
(DD& '
$strDD' |
)DD| }
;DD} ~
returnEE 
AuthenticateResultEE -
.EE- .
FailEE. 2
(EE2 3
$str	EE3 Ñ
)
EEÑ Ö
;
EEÖ Ü
}FF 
varII 
tokenClaimsII 
=II  !
_tokenServiceII" /
.II/ 0

ParseTokenII0 :
(II: ;
tokenII; @
)II@ A
;IIA B
ifJJ 
(JJ 
!JJ 
tokenClaimsJJ  
.JJ  !
IsValidJJ! (
)JJ( )
{KK 
_loggerLL 
.LL 

LogWarningLL &
(LL& '
$strLL' S
,LLS T
tokenClaimsLLU `
.LL` a
RoleNameLLa i
)LLi j
;LLj k
returnMM 
AuthenticateResultMM -
.MM- .
FailMM. 2
(MM2 3
$strMM3 Z
)MMZ [
;MM[ \
}NN 
ifQQ 
(QQ 
stringQQ 
.QQ 
IsNullOrWhiteSpaceQQ -
(QQ- .
tokenClaimsQQ. 9
.QQ9 :
RoleNameQQ: B
)QQB C
)QQC D
{RR 
_loggerSS 
.SS 

LogWarningSS &
(SS& '
$strSS' U
)SSU V
;SSV W
returnTT 
AuthenticateResultTT -
.TT- .
FailTT. 2
(TT2 3
$strTT3 X
)TTX Y
;TTY Z
}UU 
_loggerWW 
.WW 
LogDebugWW  
(WW  !
$strWW! c
,WWc d
tokenClaimsWWe p
.WWp q
RoleNameWWq y
)WWy z
;WWz {
varXX 
roleXX 
=XX 
awaitXX  
_roleRepositoryXX! 0
.XX0 1
GetByNameAsyncXX1 ?
(XX? @
tokenClaimsXX@ K
.XXK L
RoleNameXXL T
)XXT U
.XXU V
ConfigureAwaitXXV d
(XXd e
falseXXe j
)XXj k
;XXk l
ifZZ 
(ZZ 
roleZZ 
==ZZ 
nullZZ  
)ZZ  !
{[[ 
_logger\\ 
.\\ 

LogWarning\\ &
(\\& '
$str\\' n
,\\n o
tokenClaims\\p {
.\\{ |
RoleName	\\| Ñ
)
\\Ñ Ö
;
\\Ö Ü
return]] 
AuthenticateResult]] -
.]]- .
Fail]]. 2
(]]2 3
$"]]3 5
$str]]5 M
{]]M N
tokenClaims]]N Y
.]]Y Z
RoleName]]Z b
}]]b c
$str]]c z
"]]z {
)]]{ |
;]]| }
}^^ 
if`` 
(`` 
role`` 
.`` 
	IsDeleted`` "
)``" #
{aa 
_loggerbb 
.bb 

LogWarningbb &
(bb& '
$strbb' r
,bbr s
rolecc 
.cc 
RoleNamecc %
,cc% &
rolecc' +
.cc+ ,
RoleIdcc, 2
)cc2 3
;cc3 4
returndd 
AuthenticateResultdd -
.dd- .
Faildd. 2
(dd2 3
$"dd3 5
$strdd5 I
{ddI J
roleddJ N
.ddN O
RoleNameddO W
}ddW X
$strddX c
{ddc d
roleddd h
.ddh i
RoleIdddi o
}ddo p
$strddp |
"dd| }
)dd} ~
;dd~ 
}ee 
varhh 
permissionshh 
=hh  !
awaithh" '!
_permissionRepositoryhh( =
.hh= >
GetByRoleIdAsynchh> N
(hhN O
rolehhO S
.hhS T
RoleIdhhT Z
)hhZ [
.hh[ \
ConfigureAwaithh\ j
(hhj k
falsehhk p
)hhp q
;hhq r
varkk 
accessibleScreenskk %
=kk& '
permissionskk( 3
.ll 
Wherell 
(ll 
pll 
=>ll 
pll  !
.ll! "
CanViewll" )
&&ll* ,
!ll- .
pll. /
.ll/ 0
	IsDeletedll0 9
&&ll: <
pll= >
.ll> ?
Screenll? E
!=llF H
nullllI M
&&llN P
!llQ R
pllR S
.llS T
ScreenllT Z
.llZ [
	IsDeletedll[ d
)lld e
.mm 
Selectmm 
(mm 
pmm 
=>mm  
pmm! "
.mm" #
Screenmm# )
.mm) *

ScreenNamemm* 4
)mm4 5
.nn 
Distinctnn 
(nn 
)nn 
.oo 
ToListoo 
(oo 
)oo 
;oo 
varqq 
userNameqq 
=qq 
stringqq %
.qq% &
IsNullOrWhiteSpaceqq& 8
(qq8 9
tokenClaimsqq9 D
.qqD E
UserNameqqE M
)qqM N
?rr 
rolerr 
.rr 
RoleNamerr #
??rr$ &
stringrr' -
.rr- .
Emptyrr. 3
:ss 
tokenClaimsss !
.ss! "
UserNamess" *
;ss* +
varvv 
claimsvv 
=vv 
newvv  
Listvv! %
<vv% &
Claimvv& +
>vv+ ,
{ww 
newxx 
Claimxx 
(xx 

ClaimTypesxx (
.xx( )
NameIdentifierxx) 7
,xx7 8
rolexx9 =
.xx= >
RoleIdxx> D
.xxD E
ToStringxxE M
(xxM N
)xxN O
)xxO P
,xxP Q
newyy 
Claimyy 
(yy 

ClaimTypesyy (
.yy( )
Nameyy) -
,yy- .
userNameyy/ 7
)yy7 8
,yy8 9
newzz 
Claimzz 
(zz 
$strzz &
,zz& '
rolezz( ,
.zz, -
RoleIdzz- 3
.zz3 4
ToStringzz4 <
(zz< =
)zz= >
)zz> ?
,zz? @
new{{ 
Claim{{ 
({{ 
$str{{ (
,{{( )
role{{* .
.{{. /
RoleName{{/ 7
??{{8 :
string{{; A
.{{A B
Empty{{B G
){{G H
,{{H I
new|| 
Claim|| 
(|| 
$str|| (
,||( )
userName||* 2
)||2 3
}}} 
;}} 
foreach
ÄÄ 
(
ÄÄ 
var
ÄÄ 

screenName
ÄÄ '
in
ÄÄ( *
accessibleScreens
ÄÄ+ <
)
ÄÄ< =
{
ÅÅ 
claims
ÇÇ 
.
ÇÇ 
Add
ÇÇ 
(
ÇÇ 
new
ÇÇ "
Claim
ÇÇ# (
(
ÇÇ( )
$str
ÇÇ) 7
,
ÇÇ7 8

screenName
ÇÇ9 C
)
ÇÇC D
)
ÇÇD E
;
ÇÇE F
}
ÉÉ 
if
ÜÜ 
(
ÜÜ 
accessibleScreens
ÜÜ %
.
ÜÜ% &
Count
ÜÜ& +
>
ÜÜ, -
$num
ÜÜ. /
)
ÜÜ/ 0
{
áá 
claims
àà 
.
àà 
Add
àà 
(
àà 
new
àà "
Claim
àà# (
(
àà( )
$str
àà) <
,
àà< =
string
àà> D
.
ààD E
Join
ààE I
(
ààI J
$str
ààJ M
,
ààM N
accessibleScreens
ààO `
)
àà` a
)
ààa b
)
ààb c
;
ààc d
}
ââ 
var
ãã 
identity
ãã 
=
ãã 
new
ãã "
ClaimsIdentity
ãã# 1
(
ãã1 2
claims
ãã2 8
,
ãã8 9
Scheme
ãã: @
.
ãã@ A
Name
ããA E
)
ããE F
;
ããF G
var
åå 
	principal
åå 
=
åå 
new
åå  #
ClaimsPrincipal
åå$ 3
(
åå3 4
identity
åå4 <
)
åå< =
;
åå= >
var
çç 
ticket
çç 
=
çç 
new
çç  "
AuthenticationTicket
çç! 5
(
çç5 6
	principal
çç6 ?
,
çç? @
Scheme
ççA G
.
ççG H
Name
ççH L
)
ççL M
;
ççM N
_logger
èè 
.
èè 
LogDebug
èè  
(
èè  !
$strèè! å
,èèå ç
role
êê 
.
êê 
RoleId
êê 
,
êê  
role
êê! %
.
êê% &
RoleName
êê& .
,
êê. /
accessibleScreens
êê0 A
.
êêA B
Count
êêB G
)
êêG H
;
êêH I
return
íí  
AuthenticateResult
íí )
.
íí) *
Success
íí* 1
(
íí1 2
ticket
íí2 8
)
íí8 9
;
íí9 :
}
ìì 
catch
îî 
(
îî 
	Microsoft
îî 
.
îî 
IdentityModel
îî *
.
îî* +
Tokens
îî+ 1
.
îî1 2+
SecurityTokenExpiredException
îî2 O
ex
îîP R
)
îîR S
{
ïï 
_logger
ññ 
.
ññ 

LogWarning
ññ "
(
ññ" #
ex
ññ# %
,
ññ% &
$str
ññ' :
)
ññ: ;
;
ññ; <
return
óó  
AuthenticateResult
óó )
.
óó) *
Fail
óó* .
(
óó. /
$str
óó/ B
)
óóB C
;
óóC D
}
òò 
catch
ôô 
(
ôô 
	Exception
ôô 
ex
ôô 
)
ôô  
{
öö 
_logger
õõ 
.
õõ 
LogError
õõ  
(
õõ  !
ex
õõ! #
,
õõ# $
$str
õõ% H
)
õõH I
;
õõI J
return
úú  
AuthenticateResult
úú )
.
úú) *
Fail
úú* .
(
úú. /
$str
úú/ N
)
úúN O
;
úúO P
}
ùù 
}
ûû 	
	protected
§§ 
override
§§ 
Task
§§ "
HandleChallengeAsync
§§  4
(
§§4 5&
AuthenticationProperties
§§5 M

properties
§§N X
)
§§X Y
{
•• 	
_logger
¶¶ 
.
¶¶ 
LogDebug
¶¶ 
(
¶¶ 
$str
¶¶ M
,
¶¶M N
Scheme
¶¶O U
.
¶¶U V
Name
¶¶V Z
)
¶¶Z [
;
¶¶[ \
return
ßß 
base
ßß 
.
ßß "
HandleChallengeAsync
ßß ,
(
ßß, -

properties
ßß- 7
)
ßß7 8
;
ßß8 9
}
®® 	
}
©© 
}™™ 