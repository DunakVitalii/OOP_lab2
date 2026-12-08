<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" encoding="utf-8" indent="yes" />

	<xsl:template match="/">
		<html>
			<head>
				<meta charset="utf-8" />
				<title>Інформаційні ресурси кафедри</title>
				<style>
					body { font-family: 'Segoe UI', Arial, sans-serif; margin: 24px; background-color: #f8f9fa; color: #212529; }
					h1 { color: #1b4f72; border-bottom: 2px solid #2e86c1; padding-bottom: 8px; }
					table { width: 100%; border-collapse: collapse; margin-top: 16px; background: #fff; box-shadow: 0 2px 6px rgba(0,0,0,0.08); }
					th, td { border: 1px solid #dee2e6; padding: 10px 12px; text-align: left; vertical-align: top; }
					th { background-color: #2e86c1; color: #ffffff; }
					tr:nth-child(even) { background-color: #f2f6fa; }
					a { color: #1b4f72; text-decoration: none; font-weight: 600; }
					a:hover { text-decoration: underline; }
				</style>
			</head>
			<body>
				<h1>Каталог інформаційних ресурсів кафедри</h1>
				<table>
					<thead>
						<tr>
							<th>№</th>
							<th>Назва</th>
							<th>Тип</th>
							<th>Автор</th>
							<th>Факультет</th>
							<th>Кафедра</th>
							<th>Мова</th>
							<th>Доступ</th>
							<th>Дата</th>
							<th>Анотація</th>
							<th>Посилання</th>
						</tr>
					</thead>
					<tbody>
						<xsl:for-each select="DepartmentResources/Resource">
							<tr>
								<td>
									<xsl:value-of select="@id" />
								</td>
								<td>
									<strong>
										<xsl:value-of select="Title" />
									</strong>
								</td>
								<td>
									<xsl:value-of select="@type" />
								</td>
								<td>
									<xsl:value-of select="Author/FullName" />
								</td>
								<td>
									<xsl:value-of select="Author/Faculty" />
								</td>
								<td>
									<xsl:value-of select="Author/Department" />
								</td>
								<td>
									<xsl:value-of select="@language" />
								</td>
								<td>
									<xsl:value-of select="@access" />
								</td>
								<td>
									<xsl:value-of select="PublicationDate" />
								</td>
								<td>
									<xsl:value-of select="Annotation" />
								</td>
								<td>
									<a href="{Url}" target="_blank">Відкрити</a>
								</td>
							</tr>
						</xsl:for-each>
					</tbody>
				</table>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>