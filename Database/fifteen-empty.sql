--
-- PostgreSQL database dump
--

\restrict FifteenGameEmptySnapshot

-- Dumped from database version 17.7
-- Dumped by pg_dump version 17.7

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: Cells; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Cells" (
    "Id" integer NOT NULL,
    "GameId" integer NOT NULL,
    "Row" integer NOT NULL,
    "Column" integer NOT NULL,
    "Value" integer NOT NULL
);


--
-- Name: Cells_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Cells_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Cells_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Cells_Id_seq" OWNED BY public."Cells"."Id";


--
-- Name: Games; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Games" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "MoveCount" integer NOT NULL,
    "DeadlineUnixMilliseconds" bigint
);


--
-- Name: Games_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Games_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Games_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Games_Id_seq" OWNED BY public."Games"."Id";


--
-- Name: Users; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Users" (
    "Id" integer NOT NULL,
    "Name" text
);


--
-- Name: Users_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Users_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Users_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Users_Id_seq" OWNED BY public."Users"."Id";


--
-- Name: __MigrationHistory; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."__MigrationHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ContextKey" character varying(300) NOT NULL,
    "Model" bytea NOT NULL,
    "ProductVersion" character varying(32) NOT NULL
);


--
-- Name: Cells Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Cells" ALTER COLUMN "Id" SET DEFAULT nextval('public."Cells_Id_seq"'::regclass);


--
-- Name: Games Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Games" ALTER COLUMN "Id" SET DEFAULT nextval('public."Games_Id_seq"'::regclass);


--
-- Name: Users Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users" ALTER COLUMN "Id" SET DEFAULT nextval('public."Users_Id_seq"'::regclass);


--
-- Data for Name: __MigrationHistory; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."__MigrationHistory" ("MigrationId", "ContextKey", "Model", "ProductVersion") FROM stdin;
202605290623428_Initial	FifteenGame.DataAccess.EF.Migrations.Configuration	\\x1f8b0800000000000400cd57db6edc36107d2f907f20f8ec2cbd7611b48694c05d7b032359db889cbc73a5914c842255923276bfad0ffda4fe4287baaf64d98e5b1485016345cd9c99393c33b3fbd71f7f061f76b9240f60acd02aa4cbc53125a0629d089585b474e9db5fe887f76f7e0a2e937c47beb576a7de0e3d950de9bd73c5196336be879cdb452e62a3ad4edd22d639e3896627c7c7bfb2e592014250c42224f8522a2772a81ef071a5550c852bb9dce804a46dcef14d54a1926b9e832d780c215d8bd401a88f78b2b8e08e9fc73158bbb85c574f88e460e728399782637211c89412ae9476dc61ea675f2d44ce689545051e7079b72f00ed522e2d34259df5e62fadeef8c457c77ac7162a2eadd3f90f022e4f1bbad8d8fd55a4d38e4e24f41289777b5f75456a48911043c938d0d94a1a6ff414df159400bbf0104764d6f0a8d30dcacbff1d9155295d692054503ac3e511b92db752c49f607fa7bf830a5529e5306d4c1cdf1d1ce0d1add10518b7ff026953cc5542093bf46363c7ce6de053977aa5dce90925d7189c6f2574aa18d012396de0232830dc4172cb9d03a33c0654bc4ea28f62f9ff6d3494213619251bbefb0c2a73f721c58f1479dc41d29e34197c55027b129d9c29e13048c0fa2b9d5eb4ef072e30dd2681c1251db4cbe4fef14e1b09d826ea6161357c046e20234b499f4bdd7b8b5a5e8f25dca5d6773babdbbd1d0b6c662e041b5e14c8dd604e342724aa87c4ea6df4e3ad92d7182cb68f744c976d170995c03318bdc5d098e95a18eb3cbf5bee6f6f95e413b3998b9821b90d3ae47adc0d3df5adb5ff3cb9f6f9a159dfd508b6e7768de5e628f3aa72e8526b26c8c4ad1ade5c72f348bbadb42c7335d7b24f79d70d34f4af4fa608011be53de68b4d081b0d8e31fb4f69786cd245efb43cd26cd0e8e7f9853711546d420952f320122fa6eb22b3bfcbfe64c39548c1ba7a98d2e5bbc5c96823fe7fb613b336912f5851fff93610cafd4cc9b3037fb22d5ebe01ead1db03fcd3e13e1d3dcfcfecd9915dab2ca445b59931e53ac766cebf72a04f451fb0e177c1e002acc87a08ffcd5041ecc5d583b636572ad52dbb58d430a3d66444fe061c4ffcf8334ea43c76f8dacfc16a0d7fe3b24493cb7c0bc995ba295d51ba736b21dfca83b51eb0a7e3575beb30e7e0a6f04ff6df2801d3145802dca8df4a21932eeff5547c73105e268da2312bfc1a8270d9be43bad6ea85400d7d175080f2fd7007792111ccdea8883fc06b7243797d868cc7fb7694cd833c7f1187b40717826786e7b6c1e8fdfdef1be67fe0bcff1bca6848d3120d0000	6.5.2
202605290652002_GameTablesAdded	FifteenGame.DataAccess.EF.Migrations.Configuration	\\x1f8b0800000000000400ed59cd6ee33610be17e83b083c67cd38298a369077913af122e8da09e2ecde6969ec08a54855a452fbd97ae823f5153a14f52fcb96eda4d8168b5ca221e7e370e6236786fefbcfbfdc0feb903b2f10ab408a11190ece8903c2937e20562392e8e5bb9fc887f7df7fe7defae1daf992cfbb34f35053a81179d63abaa25479cf10323508032f964a2ef5c0932165bea417e7e73fd3e190024210c4721cf731113a0821fdc0cfb1141e443a617c2a7de02a93e3c83c4575662c0415310f4664122c3580f88892c10dd3ecdaf340a9c1ed24fd42240d6b4d9c6b1e30346e0e7c491c2684d44ca3e9579f15cc752cc56a1ea180f1a74d04386fc9b8826c4b57e5f4bebb3bbf30bba3a5620ee5254acbf040c0e165e62eda543fcae9a470273af4161daf3766d7a95347640c9c13a7b9d0d598c766d22e7fa75001a8818138733a279e15bc417a99bf33679c709dc4301290e898a1f243b2e081f72b6c9ee46f20462241a32a66a3e1385613a0e8219611c47af308cb6c33773e71685d8f36150bb58a8eddea9dd09717c499e1e26cc1a16045c52d732d63f8080262a6c17f605a432c0c06a47e6dadde58cb3867ff7abb311ee51fa7018c254f42711ac617c6133804c2a525f376f2d1b8e8443e9ab16f7cecc347bc0de353f938952f309678a1bf091d8c8527d2c1407ca3431f3accd2b36757c32c89350071a66cfd09c44a3f63a4d99aa01fd7e0e792cc82cf22c0920195749c1c146893ae5980e66606548254cbe6adf8634c330aa86cd5fac62cfc1c7425cb29e294b6d8d26060b31fddad6cccd9a66cafaa3dca867ddb942db1b7b9aa704a5906515b07e5f512ed2898dc298b228c5aa580ca24cedc564fe377f3c36b88d062504f6d29250a6b8b9590836c058d5193767c9804b1d226b20b667833f6c3d6b40e0a7438395fb41ae5e6392c5d9fcf36ffb708d75d4d5a9634604bdf4e70bb211eb074e750989695562db5b4aa659cc55b0eba4dcd5d97c52eedbcb2a822e4b2fe28696d51854805fdf5f3d2a20a91cbfaa364c545152413b5315cda884233fab415fec605dce4522fa6d92be1f599965e2987336dbbdadb302daf19aa08b9ac3f4aa56aa80255c45f4daced0dfefab14e33c0e1b1deaef636b1b60541557fb625e7bd796c5a99b139a558bdc8908d4ce8665969fffb422b4dd929c441d7bc04be4951b368a57ee7a564ca44b004a56d7148863f0e2e1a0f105fcf630055cae73d5e04fef5ea3610fa07e2ec2d600f6c4eea0db75de3f87efb28fd7abb7d1444addbee817058b3fd3f0975bd973dcacfad56f6357dddbeb7ffbbbeae368ab6432b014eed01db7dc2fed6aeb3b3b397f7884469038f265b1bb376b047dfd7d9f6752067bd628fa6b0b327ec40ce1ac9233bc676fe7369f515debd0115ac4a08f3262fc03379a604cde7dc89a5cc19819baa5a944f699e2cd0cc379550ac8325f3340e9b92287d61486fb711b90d17e0df89fb444789be560ac205afbd58b874f7fa695b5cb7d9bd8fcc977a8d2da099016e01eec52f49c0fdc2eec9963ba103c2503b3b8568d55c9bd3b8da144833297a0265eebb81088439c34f10461cc1d4bd98b31738c636a4d72758316f935735dd20fb035177bb7b13b055cc42956194fae697256a7e5a7aff0fbae6dbee8c1a0000	6.5.2
202605290656113_EntitiesLinked	FifteenGame.DataAccess.EF.Migrations.Configuration	\\x1f8b0800000000000400ed5acd6ee33610be17e83b103a16592b3f45d106f62e52275904dd38419c5df41630d2d8114a51aa48a50e8a3e590f7da4be4287a27e2851b2e5d8f16e8ac55ed61467389cf96638fc987ffffe67f86e1132f2088908223e720e06fb0e01ee457ec0e7232795b3373f3aefde7efbcdf0cc0f17e45331ef48cd43492e46ce8394f1b1eb0aef01422a0661e02591886672e045a14bfdc83ddcdfffc93d3870015538a88b90e14dca651042f6037f8e23ee412c53ca2e231f98c8c7f1cb34d34a26340411530f46ce79309300fc3d8e0c4ea9a4279e07420cceceb35fa849c2423ae48405148d9b029b3984721e492ad1f4e38f02a63289f87c1ae30065b74f31e0bc196502f22d1d57d3fbee6eff50edcead040b555e2a6414aea9f0e0287797db147f96d39dd29de8d03374bc7c52bbce9c3a72c6c098439a0b1d8f59a2262df377a62a0031502af648e7c4bd1237082ff56f8f8c5326d304461c52995014be4eef59e0fd024fb7d16fc0473c45a30cb3d170fc561bc0a1eb248a21914f3730cb3773e13bc4adcbb94dc152cc90d15bbde0f2e8d021135c9cde33285161b8652aa304de0387844af0afa9949070a50332bf5aab37d652ce59bdde721d37d11f9b2918472c0df9663a3e5196c29a2a26f43198676e6cf18a436e80651fc54310ebc41da80f770a5dc221e74914de442c9fae47ef6e693207ccf6dbc8fa348dd2c46b1831742bf82f4d0a6dd14649a1be7d4d8a3e49812539d934292ea347184778aa6c0b9339ea9e03ca02792da02cf0dad70ae59a5623d4873ba5b86644356a6586f169a3ccd0166d94194ac5d7cce8931993ac0ce9d5b06bc19ecc219774f101f85c3e20e8e902a31f2cc02f46720b3ef2005b38149249ba661d6ec7fc4ab83531df82c43e703b1122f2826c75c3a63cdbeabb38e33ee94e3dedb2225dd16b88a02046cce0a2d8e63a4d6c5cf1536020819c78ba4d1b53e151df761e1aeef730a44cbfca10dd68d50df9ced28fe08444a18332ec6505c23de0d24672c0bd20a6acd3030d899ee857fb2b7537bf9c420c5c01b773b77d162d3a207be1527fc3e1ab3c32740dd42c079301e3ae18b661ba8aa1ae7e3b01535b2d5f8eea2d81c9f6c00ec064efb6cfa245e7b00330e97aa5ae972801496e807188d56e9fd6f98896e647a4c8ab7233ee4afd1464bdfda8aa64ad88b8cb85f3426d096bd0ac10563e6d13d6d06f081bceaa2f5f3448c604bb7d6a466d69492fed2cf767457d692536e473db9ac958df4c8f8d9aa7a2bdd1ae62b3aadc1886e6b158b2d1962ab1ca514b365a1ccb25cc2b22c6d54c4cc1d8b81d94cdf092c631f6290685938f90a9e66fc66fa6ebb318a1d6e17aa285cc28ad2d57c2ae8bcea1f1555d7c7d380f122155aede53d5298dfdd09ad691d41d69532c6ae6ad1daf22998ad9eaff5609e9e6b374dedb253157778edb0d5531cdfacd06d26db18c57a38c262dadad2607ba6b7ab77471b29b1aba4efb6e2d19bb61aac806facb17e486a9a218ebaf25a7374c25f990ad63e836a2601d4656f8ad2ea08ea55e48ebaa2c9b222d3b24d6475abbd8cb20ad38f64d0d5dad40b7168332301519c35f4cacf539b0fd586767fafab16e177b9958eb2bb0293f69e9625e3c36d6c9d89c52ae5e9e908d9370989f4aab5f38ac634a4f7108bae631f0d5113589e7e277568d5c521ecc40484d8738073f0c0e1b4f205fce73842b84cf7abc49ec9ccfc19bc0f70e5949d9acc94cd6297fbd86753db8c0bbca62e4fc99c91c938b5fefb4d81eb94a30bcc7649ffcb5c943815e76a3778267a9a83d13f4d0b01e41ff3f41489dffee8d102db611422cd67c9b21b24f89d71b229388d537fc4a81cdb16e9dddfc5c84a6661b76c761ee8269eab849bd4ea6f2739193bd40b9453e72577cf6eb601d6d1e633599d8c925eae672e4c4d9931a065557b5768eac8d69ec241a3b34b793526d3464270bd9a1b9952e7b518ed262db969275661c2a7ae68be1212dea7125c5ba72fbdbe11aed9b13a694f1176498ca2298572ad4df9371f06ac954ceb9e0b3a8c8e98645c59466970492faea0e9dc860463d899fd5653a7b8dcd1adc917316de837fc1af5219a712b70ce13dabbdeeaadab06cfd8c50addb3cbc8ab357d86d6c01cd0c700b70c57f4e03e697769fb7f4771d2a54d1c93b2a154ba93aabf953a96912f19e8a72f795b5f216c298a13271c5a7f4119e631b82f503cca9f754dc87bb95ac0e44ddedc3d380ce131a8a5c47258f3f11c37eb878fb1ff946c4ba48290000	6.5.2
202612092312414_RoundDeadline	FifteenGame.DataAccess.EF.Migrations.Configuration	\\x1f8b0800000000000400ed5add6edb3614be1fb0771074b59fd48a9362eb02bb45e62445b0c629e2b4d85dc048c70e318ad2442a7530ecc976b147da2bec5094644a946cd94edc1f14bda9299e8f8787df210f3fe6bf7ffe1dbc9a87ccb98744d0880fdd7e6fdf7580fb5140f96ce8a672faec85fbeae5b7df0c4e8370eebc2ffa1daa7e68c9c5d0bd93323ef23ce1df4148442fa47e1289682a7b7e147a2488bc83fdfd5fbc7edf03847011cb71065729973484ec07fe1c45dc8758a6845d44013091b7e3974986ea8c490822263e0cdd333a9500fc35b6f44e8824c7be0f42f44ecfb25f8824612e5de7985182ce4d804d5d87701e4922d1f5a37702263289f86c12630361d70f3160bf296102f2291d2dba779dddfe819a9db7302ca0fc54c8285c13b07f9887cbab9b6f1474b70c2706f414032f1fd4acb3a00edd1130e63af5818e462c519d96c53b83a2207a0a62cf69edb857f206e9a5feed39a394c9348121875426048ddfa6b78cfabfc1c375f407f0214fd129c36d741cbf551ab0e96d12c590c8872b98e693390f5cc7abda7975c3d2ccb0d1533de7f2f0c075c63838b96550b2c208cb444609bc060e099110bc255242c215066471b546af8da582b37abce51857d187ed0046114b43be1dc67bc2525813624ceee92c0b6343545ce70a58f651dcd158276e4f7db851ec12ae739644e155c4f2eebaf5e69a2433c06cbf8eac4f93284dfc9a13036f41ffa549a13dda2a29d4b7af49d12529704b4eb64d8a8be81e46119e2adbc19c000918e5f08ed3f905658c0af0231e0803f5a7e7dd899d5377136617f46d607641faae5ea8f8363aa13edc28e08a138b562bbd8c4f5ba597f668abf452105fd3ab4b7a8db3bd4c8f86a50f1676ae7341e66f80cfe41d660e99e3ead33904454bee01e600d68168249374cdcdbc99f32be956e77c0313bbd0ed5888c8a7d9e8864f79b6556771ca03a73df574c88a74c5a82183688c9cc141b15676ebdcb8e427c0408273eceb5a6f44844f023b78e878d0c19132fd168ee86aadeac80f163e921312c50ec2b020164877caa5cd64ca7d1a13d61a819a4547f6abf995d8f52f27100357c46d9d6d97418b32ca1eb8c4af057c5544069ec19ae5643268dcb6864d9c5eaca1defd7642a6a6bd7c39ab1f894c76047640267bb65d062dca8f1d9049ef57ea8e8a1690e40e188758e50a6b9d8fe8697e448a7c57aeafbb829f80ac961f8b5db2b28978cb8df38dda32d6a45961ac62da64aca95f333682551dbe28908c0e76f9545fb5a55b7ae967393f6bd597eec4867dee5b3d19ab93e93051f354b427dab6d9acda6e0c47f3b55832d1865d6255a0964cb438964b9a2fd41c4fcb3985ece3b5e83e830b12c758a7183a50dee24cb408347a36595f0a093586e78b0645a4f4b61c09ab2e3283da57757b0ee08c2642aa5cbd25aa521a05a1d5ad25a95bd2a618d4cc5b7bbd8a642a7aabff5b5b48bb28a6f3dede1273b8339c6ea836d3acdeac31dd36cbc439c248d250da6a85a17d4f6fb72e4e7613a1edb46f47c9241213226be86e5f28242644d1d61d25d7484c90bcc9c61878b555b00e236bf9ad2aa0caa54e4c6bdb59b6655a7648accfb466b3a7615a71ec9b086da5403b8aa13b9840467377ac76f1c1846eeff5c9b04a9f388fcfaaac7a589f55cd664fc32a7dd936edc70df5d293af8d7506d7bb94a3976771edcc1de4e7dfea0719eb40d45d5c0743734f0375188ee399f8932d5a2e08a75310520b2f6effe75effc0f9ee046e29e14ef6eb59bf17cf8259fff0c7fef7b5c79c4fe761c51322601d5e57762e2ae175e4b9ebacd48dd61447ab8f177a0ceb8e728e17a6f9d0fd2bb33972ce7fbfd1667bce65822b7fe4ec3b7f6ff3e4a187ddeac5632388ca83470784f59e1abe10865495fcce0cd1665b31c4d2ff375ae455f23f82be30416d65743d09fc0b59765361d6d2c52621da58b6fd584aad96517627ceee42426bb9227e9e12ecc7525d3b91f21185d65d09f59f879c6a0b34ab55d2569154d7b24337cede0a7151f5aed62cfe3549a8ad0a6a0b72b3dad6a4afb6caab2dc88d3ae0938aaf968cb8548534d761a13b7d3202aba5a9aed48e574eff714454fba2862965fc7d1da6b2a0b30584fa6b3b0e7e2599ca3ee77c1a15395df3a8e852afbc4092405dd91349a7c497f859ddddb367e6ac681ebaa7e12d04e7fc3295712a71ca10deb2cab3b5da1b968d9f29c5559f079771f6bcfc18534037294e012ef9af296541e9f7594359df02a1369dbca2526b295565357b2891c611ef089487afdc2baf218c1982894b3e21f7b0896f48d6373023fe4371fd6e0759bd10d5b00f4e289925241439c6c21e7f22878370fef27f01fd5fa6662a0000	6.5.2
\.


--
-- Name: Cells_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Cells_Id_seq"', 1, false);


--
-- Name: Games_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Games_Id_seq"', 1, false);


--
-- Name: Users_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Users_Id_seq"', 1, false);


--
-- Name: Cells PK_public.Cells; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Cells"
    ADD CONSTRAINT "PK_public.Cells" PRIMARY KEY ("Id");


--
-- Name: Games PK_public.Games; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Games"
    ADD CONSTRAINT "PK_public.Games" PRIMARY KEY ("Id");


--
-- Name: Users PK_public.Users; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "PK_public.Users" PRIMARY KEY ("Id");


--
-- Name: __MigrationHistory PK_public.__MigrationHistory; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."__MigrationHistory"
    ADD CONSTRAINT "PK_public.__MigrationHistory" PRIMARY KEY ("MigrationId", "ContextKey");


--
-- Name: Cells_IX_GameId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "Cells_IX_GameId" ON public."Cells" USING btree ("GameId");


--
-- Name: Games_IX_UserId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "Games_IX_UserId" ON public."Games" USING btree ("UserId");


--
-- Name: Cells FK_public.Cells_public.Games_GameId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Cells"
    ADD CONSTRAINT "FK_public.Cells_public.Games_GameId" FOREIGN KEY ("GameId") REFERENCES public."Games"("Id") ON DELETE CASCADE;


--
-- Name: Games FK_public.Games_public.Users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Games"
    ADD CONSTRAINT "FK_public.Games_public.Users_UserId" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- PostgreSQL database dump complete
--

\unrestrict FifteenGameEmptySnapshot
